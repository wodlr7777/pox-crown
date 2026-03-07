[CmdletBinding()]
param(
    [string]$ProjectPath = ".",
    [int]$ExpectedEditModeTotal = 71,
    [int]$ExpectedPlayModeTotal = 9
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Get-TestSummary {
    param(
        [Parameter(Mandatory = $true)]
        [string]$XmlPath
    )

    if (-not (Test-Path -Path $XmlPath -PathType Leaf)) {
        throw "결과 파일이 없습니다: $XmlPath"
    }

    [xml]$xmlDocument = Get-Content -Path $XmlPath -Raw
    $testRunNode = $xmlDocument.SelectSingleNode("/test-run")
    if ($null -eq $testRunNode) {
        throw "test-run 노드를 찾을 수 없습니다: $XmlPath"
    }

    return [PSCustomObject]@{
        Total = [int]$testRunNode.GetAttribute("total")
        Failed = [int]$testRunNode.GetAttribute("failed")
        Result = $testRunNode.GetAttribute("result")
    }
}

$resolvedProjectPath = (Resolve-Path -Path $ProjectPath).Path
$runTestsScriptPath = Join-Path $resolvedProjectPath "tools\Run-UnityTests.ps1"
$resultDirectory = Join-Path $resolvedProjectPath "TestResults"
$editModeXmlPath = Join-Path $resultDirectory "editmode.xml"
$playModeXmlPath = Join-Path $resultDirectory "playmode.xml"

if (-not (Test-Path -Path $runTestsScriptPath -PathType Leaf)) {
    Write-Host "MVP 기준선 검증 실패: 테스트 실행 스크립트를 찾을 수 없습니다."
    exit 1
}

& $runTestsScriptPath -Mode Both -ProjectPath $resolvedProjectPath
$runExitCode = 0
$lastExitCodeVar = Get-Variable -Name LASTEXITCODE -Scope Global -ErrorAction SilentlyContinue
if ($null -ne $lastExitCodeVar) {
    $runExitCode = [int]$lastExitCodeVar.Value
}

try {
    $editModeSummary = Get-TestSummary -XmlPath $editModeXmlPath
    $playModeSummary = Get-TestSummary -XmlPath $playModeXmlPath
}
catch {
    Write-Host "MVP 기준선 검증 실패: 결과 파일 누락"
    exit 1
}

if ($editModeSummary.Failed -gt 0 -or $playModeSummary.Failed -gt 0 -or $runExitCode -eq 2) {
    Write-Host "MVP 기준선 검증 실패: 테스트 실패"
    exit 1
}

if ($editModeSummary.Total -lt $ExpectedEditModeTotal -or $playModeSummary.Total -lt $ExpectedPlayModeTotal) {
    Write-Host "MVP 기준선 검증 실패: 기준선 미달"
    exit 1
}

if ($runExitCode -ne 0) {
    Write-Host "MVP 기준선 검증 실패: 결과 파일 누락"
    exit 1
}

Push-Location $resolvedProjectPath
$gitStatus = git status --short
Pop-Location
if (-not [string]::IsNullOrWhiteSpace(($gitStatus | Out-String).Trim())) {
    Write-Host "MVP 기준선 검증 실패: 작업트리 오염"
    exit 1
}

Write-Host "MVP 기준선 검증 통과"
exit 0
