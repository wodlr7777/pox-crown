[CmdletBinding()]
param(
    [string]$ProjectPath = ".",
    [string]$ResultDirectory
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$resolvedProjectPath = (Resolve-Path -Path $ProjectPath).Path
if ([string]::IsNullOrWhiteSpace($ResultDirectory)) {
    $ResultDirectory = Join-Path -Path $resolvedProjectPath -ChildPath "TestResults"
}

if (-not (Test-Path -Path $ResultDirectory -PathType Container)) {
    New-Item -ItemType Directory -Path $ResultDirectory | Out-Null
}

function Test-DirectoryWritable {
    param(
        [Parameter(Mandatory = $true)]
        [string]$Path
    )

    if (-not (Test-Path -Path $Path -PathType Container)) {
        New-Item -ItemType Directory -Path $Path -Force | Out-Null
    }

    $probeFilePath = Join-Path -Path $Path -ChildPath ("preflight-write-probe-{0}.tmp" -f [Guid]::NewGuid().ToString("N"))
    try {
        "probe" | Set-Content -Path $probeFilePath -Encoding utf8
        Remove-Item -Path $probeFilePath -Force -ErrorAction SilentlyContinue
        return $true
    }
    catch {
        return $false
    }
}

$issues = New-Object System.Collections.Generic.List[object]

$unityProcesses = @(Get-Process -ErrorAction SilentlyContinue | Where-Object { $_.ProcessName -eq "Unity" })
if ($unityProcesses.Count -gt 0) {
    $issues.Add([PSCustomObject]@{
            Code = "UNITY_PROCESS_ACTIVE"
            Message = "Unity Editor 프로세스가 실행 중입니다. 종료 후 재시도하세요."
            Details = "Count=$($unityProcesses.Count); Pids=$($unityProcesses.Id -join ',')"
        })
}

$lockFilePath = Join-Path -Path $resolvedProjectPath -ChildPath "Temp\\UnityLockfile"
if (Test-Path -Path $lockFilePath -PathType Leaf) {
    $lockFile = Get-Item -Path $lockFilePath
    $issues.Add([PSCustomObject]@{
            Code = "PROJECT_LOCKED"
            Message = "프로젝트 잠금 파일이 존재합니다."
            Details = "Path=$lockFilePath; Length=$($lockFile.Length); LastWriteTime=$($lockFile.LastWriteTime.ToString("s"))"
        })
}

$localLowRootPath = Join-Path -Path $env:USERPROFILE -ChildPath "AppData\\LocalLow"
$unityLocalLowPath = Join-Path -Path $localLowRootPath -ChildPath "Unity"
$unityLocalPath = Join-Path -Path $env:LOCALAPPDATA -ChildPath "Unity"

if (-not (Test-DirectoryWritable -Path $unityLocalLowPath)) {
    $issues.Add([PSCustomObject]@{
            Code = "LOCALLOW_NOT_WRITABLE"
            Message = "LocalLow\\Unity 경로에 쓰기 권한이 없습니다."
            Details = "Path=$unityLocalLowPath"
        })
}

if (-not (Test-DirectoryWritable -Path $unityLocalPath)) {
    $issues.Add([PSCustomObject]@{
            Code = "LOCALLOW_NOT_WRITABLE"
            Message = "Local\\Unity 경로에 쓰기 권한이 없습니다."
            Details = "Path=$unityLocalPath"
        })
}

$licensingProcesses = @(Get-Process -ErrorAction SilentlyContinue | Where-Object { $_.ProcessName -eq "Unity.Licensing.Client" })
if ($licensingProcesses.Count -gt 1) {
    $issues.Add([PSCustomObject]@{
            Code = "LICENSING_MULTI_INSTANCE"
            Message = "Unity.Licensing.Client 프로세스가 다중 실행 중입니다."
            Details = "Count=$($licensingProcesses.Count); Pids=$($licensingProcesses.Id -join ',')"
        })
}

$timestamp = Get-Date -Format "yyyyMMdd-HHmmss"
$reportPath = Join-Path -Path $ResultDirectory -ChildPath ("preflight-{0}.json" -f $timestamp)
$preflightResult = [PSCustomObject]@{
    Timestamp = (Get-Date).ToString("o")
    ProjectPath = $resolvedProjectPath
    IsReady = ($issues.Count -eq 0)
    IssueCount = $issues.Count
    Issues = $issues
}

$preflightResult | ConvertTo-Json -Depth 5 | Set-Content -Path $reportPath -Encoding utf8

if ($issues.Count -eq 0) {
    Write-Host "[Preflight] 상태=성공"
    Write-Host "[Preflight] report=$reportPath"
    exit 0
}

Write-Host "[Preflight] 상태=실패"
Write-Host "[Preflight] report=$reportPath"
foreach ($issue in $issues) {
    Write-Host ("[Preflight] code={0} message={1} details={2}" -f $issue.Code, $issue.Message, $issue.Details)
}

exit 1
