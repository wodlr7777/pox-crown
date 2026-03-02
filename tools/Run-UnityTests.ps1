[CmdletBinding()]
param(
    [ValidateSet("EditMode", "PlayMode", "Both")]
    [string]$Mode = "Both",
    [string]$ProjectPath = ".",
    [string]$UnityEditorPath,
    [switch]$PreflightOnly,
    [switch]$SkipPreflight
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$defaultUnityEditorPath = "C:\Program Files\Unity\Hub\Editor\6000.3.6f1\Editor\Unity.exe"

if ([string]::IsNullOrWhiteSpace($UnityEditorPath)) {
    if (-not [string]::IsNullOrWhiteSpace($env:UNITY_EDITOR_PATH)) {
        $UnityEditorPath = $env:UNITY_EDITOR_PATH
    }
    else {
        $UnityEditorPath = $defaultUnityEditorPath
    }
}

if (-not (Test-Path -Path $UnityEditorPath -PathType Leaf)) {
    Write-Error "Unity Editor 경로를 찾을 수 없습니다: $UnityEditorPath"
    exit 1
}

$resolvedProjectPath = (Resolve-Path -Path $ProjectPath).Path
$resultDirectory = Join-Path -Path $resolvedProjectPath -ChildPath "TestResults"
$preflightScriptPath = Join-Path -Path $resolvedProjectPath -ChildPath "tools\\TestEnv-Preflight.ps1"

if (-not (Test-Path -Path $resultDirectory -PathType Container)) {
    New-Item -ItemType Directory -Path $resultDirectory | Out-Null
}

function Get-LogDiagnosticsMessage {
    param(
        [Parameter(Mandatory = $true)]
        [string]$LogPath
    )

    if (-not (Test-Path -Path $LogPath -PathType Leaf)) {
        return "로그 파일이 없습니다. Unity 실행 자체가 시작되지 않았을 수 있습니다."
    }

    $logText = Get-Content -Path $LogPath -Raw -ErrorAction SilentlyContinue
    if ([string]::IsNullOrWhiteSpace($logText)) {
        return "로그 파일이 비어 있습니다. Unity 초기화 직후 종료되었을 수 있습니다."
    }

    if ($logText -match "Failed to acquire global mutex Unity-LicenseClient-") {
        return "라이선싱 mutex 충돌이 감지되었습니다. Unity/Unity.Licensing.Client 잔여 프로세스를 정리한 뒤 재시도하세요."
    }

    if ($logText -match "Could not establish a connection with the Unity Package Manager") {
        return "UPM IPC 연결 실패가 감지되었습니다. Unity 완전 종료 후 재실행하거나 Unity Hub를 재시작한 뒤 재시도하세요."
    }

    return "로그에서 대표적인 환경 오류 패턴을 찾지 못했습니다. 로그를 직접 확인해 주세요."
}

function Get-TestSummary {
    param(
        [Parameter(Mandatory = $true)]
        [string]$XmlPath
    )

    [xml]$xmlDocument = Get-Content -Path $XmlPath -Raw
    $testRunNode = $xmlDocument.SelectSingleNode("/test-run")
    if ($null -eq $testRunNode) {
        throw "test-run 노드를 찾을 수 없습니다."
    }

    $totalText = $testRunNode.GetAttribute("total")
    $failedText = $testRunNode.GetAttribute("failed")
    $resultText = $testRunNode.GetAttribute("result")

    if ([string]::IsNullOrWhiteSpace($totalText) -or [string]::IsNullOrWhiteSpace($failedText)) {
        throw "total/failed 속성을 찾을 수 없습니다."
    }

    return @{
        Total = [int]$totalText
        Failed = [int]$failedText
        Result = $resultText
    }
}

function Wait-ForTestResult {
    param(
        [Parameter(Mandatory = $true)]
        [string]$XmlPath,
        [int]$TimeoutSeconds = 600
    )

    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while ((Get-Date) -lt $deadline) {
        if (Test-Path -Path $XmlPath -PathType Leaf) {
            try {
                $null = Get-TestSummary -XmlPath $XmlPath
                return $true
            }
            catch {
                # XML 쓰기가 완료될 때까지 대기한다.
            }
        }

        Start-Sleep -Seconds 1
    }

    return $false
}

function Wait-ForProjectUnlock {
    param(
        [int]$TimeoutSeconds = 180
    )

    $lockFilePath = Join-Path -Path $resolvedProjectPath -ChildPath "Temp\\UnityLockfile"
    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)

    while ((Get-Date) -lt $deadline) {
        if (-not (Test-Path -Path $lockFilePath -PathType Leaf)) {
            return $true
        }

        Start-Sleep -Seconds 1
    }

    return $false
}

function Invoke-TestRun {
    param(
        [Parameter(Mandatory = $true)]
        [string]$Platform
    )

    $lowerPlatform = $Platform.ToLower()
    $xmlPath = Join-Path -Path $resultDirectory -ChildPath "$lowerPlatform.xml"
    $logPath = Join-Path -Path $resultDirectory -ChildPath "$lowerPlatform.log"

    Remove-Item -Path $xmlPath -Force -ErrorAction SilentlyContinue
    Remove-Item -Path $logPath -Force -ErrorAction SilentlyContinue

    if (-not (Wait-ForProjectUnlock -TimeoutSeconds 180)) {
        return @{
            Platform = $Platform
            XmlPath = $xmlPath
            LogPath = $logPath
            Total = 0
            Failed = 0
            Result = "Unknown"
            ExitCode = 1
            Message = "프로젝트 잠금 해제가 제한 시간 내에 완료되지 않았습니다."
        }
    }

    Write-Host "[$Platform] 테스트 실행 시작"
    & $UnityEditorPath `
        -batchmode `
        -nographics `
        -projectPath $resolvedProjectPath `
        -runTests `
        -testPlatform $Platform `
        -testResults $xmlPath `
        -logFile $logPath
    $unityExitCode = 0
    $lastExitCodeVar = Get-Variable -Name LASTEXITCODE -Scope Global -ErrorAction SilentlyContinue
    if ($null -ne $lastExitCodeVar) {
        $unityExitCode = [int]$lastExitCodeVar.Value
    }

    if (-not (Wait-ForTestResult -XmlPath $xmlPath -TimeoutSeconds 600)) {
        $diagnosticsMessage = Get-LogDiagnosticsMessage -LogPath $logPath
        return @{
            Platform = $Platform
            XmlPath = $xmlPath
            LogPath = $logPath
            Total = 0
            Failed = 0
            Result = "Unknown"
            ExitCode = 1
            Message = "결과 XML 생성 또는 파싱이 제한 시간 내에 완료되지 않았습니다. 진단: $diagnosticsMessage"
        }
    }

    try {
        $summary = Get-TestSummary -XmlPath $xmlPath
    }
    catch {
        return @{
            Platform = $Platform
            XmlPath = $xmlPath
            LogPath = $logPath
            Total = 0
            Failed = 0
            Result = "Unknown"
            ExitCode = 1
            Message = "결과 XML 파싱에 실패했습니다: $($_.Exception.Message)"
        }
    }

    if ($summary.Total -lt 1) {
        return @{
            Platform = $Platform
            XmlPath = $xmlPath
            LogPath = $logPath
            Total = $summary.Total
            Failed = $summary.Failed
            Result = $summary.Result
            ExitCode = 1
            Message = "실행된 테스트 수가 0입니다."
        }
    }

    if ($summary.Failed -gt 0 -or $summary.Result -eq "Failed") {
        return @{
            Platform = $Platform
            XmlPath = $xmlPath
            LogPath = $logPath
            Total = $summary.Total
            Failed = $summary.Failed
            Result = $summary.Result
            ExitCode = 2
            Message = "실패한 테스트가 있습니다."
        }
    }

    if ($unityExitCode -ne 0) {
        return @{
            Platform = $Platform
            XmlPath = $xmlPath
            LogPath = $logPath
            Total = $summary.Total
            Failed = $summary.Failed
            Result = $summary.Result
            ExitCode = 1
            Message = "Unity 종료 코드가 비정상입니다: $unityExitCode"
        }
    }

    return @{
        Platform = $Platform
        XmlPath = $xmlPath
        LogPath = $logPath
        Total = $summary.Total
        Failed = $summary.Failed
        Result = $summary.Result
        ExitCode = 0
        Message = "성공"
    }
}

if (-not $SkipPreflight) {
    if (-not (Test-Path -Path $preflightScriptPath -PathType Leaf)) {
        Write-Error "Preflight 스크립트를 찾을 수 없습니다: $preflightScriptPath"
        exit 1
    }

    Write-Host "[Preflight] 실행 시작"
    & $preflightScriptPath -ProjectPath $resolvedProjectPath -ResultDirectory $resultDirectory
    $preflightExitCode = 0
    $preflightExitCodeVar = Get-Variable -Name LASTEXITCODE -Scope Global -ErrorAction SilentlyContinue
    if ($null -ne $preflightExitCodeVar) {
        $preflightExitCode = [int]$preflightExitCodeVar.Value
    }

    if ($preflightExitCode -ne 0) {
        Write-Host "[Preflight] 환경 점검 실패로 테스트를 중단합니다."
        exit 1
    }
}
else {
    Write-Host "[Preflight] -SkipPreflight 옵션으로 건너뜁니다."
}

if ($PreflightOnly) {
    Write-Host "[Preflight] -PreflightOnly 옵션으로 점검만 수행하고 종료합니다."
    exit 0
}

$targetPlatforms = switch ($Mode) {
    "EditMode" { @("EditMode") }
    "PlayMode" { @("PlayMode") }
    "Both" { @("EditMode", "PlayMode") }
}

$overallExitCode = 0
$runResults = @()

foreach ($platform in $targetPlatforms) {
    $runResult = Invoke-TestRun -Platform $platform
    $runResults += $runResult

    Write-Host ("[{0}] total={1}, failed={2}, result={3}" -f $runResult.Platform, $runResult.Total, $runResult.Failed, $runResult.Result)
    Write-Host ("[{0}] xml={1}" -f $runResult.Platform, $runResult.XmlPath)
    Write-Host ("[{0}] log={1}" -f $runResult.Platform, $runResult.LogPath)
    Write-Host ("[{0}] 상태={1}" -f $runResult.Platform, $runResult.Message)

    if ($runResult.ExitCode -gt $overallExitCode) {
        $overallExitCode = $runResult.ExitCode
    }
}

switch ($overallExitCode) {
    0 { Write-Host "전체 테스트 실행이 성공했습니다." }
    1 { Write-Host "전체 테스트 실행 중 환경/결과 검증 오류가 발생했습니다." }
    2 { Write-Host "전체 테스트 실행 중 실패한 테스트가 있습니다." }
    default { Write-Host "알 수 없는 오류 코드: $overallExitCode" }
}

exit $overallExitCode
