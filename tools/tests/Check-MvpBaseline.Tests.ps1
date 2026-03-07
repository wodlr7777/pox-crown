$scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectRoot = Split-Path -Parent $scriptRoot
$scriptUnderTest = Join-Path $projectRoot "Check-MvpBaseline.ps1"

function New-MvpBaselineTestRepo {
    param(
        [int]$EditModeTotal = 70,
        [int]$EditModeFailed = 0,
        [int]$PlayModeTotal = 9,
        [int]$PlayModeFailed = 0,
        [switch]$SkipResultFiles,
        [int]$RunExitCode = 0
    )

    $rootPath = Join-Path $env:TEMP ("mvp-baseline-test-" + [Guid]::NewGuid().ToString("N"))
    $toolsPath = Join-Path $rootPath "tools"
    $testResultsPath = Join-Path $rootPath "TestResults"
    $assetsPath = Join-Path $rootPath "Assets"
    $editResult = if ($EditModeFailed -eq 0) { "Passed" } else { "Failed" }
    $playResult = if ($PlayModeFailed -eq 0) { "Passed" } else { "Failed" }

    New-Item -ItemType Directory -Path $rootPath | Out-Null
    New-Item -ItemType Directory -Path $toolsPath | Out-Null
    New-Item -ItemType Directory -Path $testResultsPath | Out-Null
    New-Item -ItemType Directory -Path $assetsPath | Out-Null

    @"
TestResults/
UserSettings/
"@ | Set-Content -Path (Join-Path $rootPath ".gitignore") -Encoding utf8

    "baseline" | Set-Content -Path (Join-Path $assetsPath "tracked.txt") -Encoding utf8

    if ($SkipResultFiles) {
        $runTestsScript = @"
param(
    [string]`$Mode = "Both",
    [string]`$ProjectPath = "."
)
exit $RunExitCode
"@
    }
    else {
        $runTestsScript = @"
param(
    [string]`$Mode = "Both",
    [string]`$ProjectPath = "."
)

`$resolvedProjectPath = (Resolve-Path `$ProjectPath).Path
`$resultDirectory = Join-Path `$resolvedProjectPath "TestResults"
if (-not (Test-Path `$resultDirectory)) {
    New-Item -ItemType Directory -Path `$resultDirectory | Out-Null
}

@'
<test-run total="$EditModeTotal" failed="$EditModeFailed" result="$editResult"></test-run>
'@ | Set-Content -Path (Join-Path `$resultDirectory "editmode.xml") -Encoding utf8
"edit" | Set-Content -Path (Join-Path `$resultDirectory "editmode.log") -Encoding utf8

@'
<test-run total="$PlayModeTotal" failed="$PlayModeFailed" result="$playResult"></test-run>
'@ | Set-Content -Path (Join-Path `$resultDirectory "playmode.xml") -Encoding utf8
"play" | Set-Content -Path (Join-Path `$resultDirectory "playmode.log") -Encoding utf8
exit $RunExitCode
"@
    }

    $runTestsScript | Set-Content -Path (Join-Path $toolsPath "Run-UnityTests.ps1") -Encoding utf8

    Push-Location $rootPath
    git init | Out-Null
    git config user.email "codex@example.com"
    git config user.name "Codex"
    git add .
    git commit -m "init" | Out-Null
    Pop-Location

    return $rootPath
}

Describe "Check-MvpBaseline" {
    It "깨끗한 저장소와 기준선 수치가 맞으면 성공한다" {
        $testRepo = New-MvpBaselineTestRepo

        $output = & powershell -ExecutionPolicy Bypass -File $scriptUnderTest -ProjectPath $testRepo 2>&1 | Out-String
        $exitCode = $LASTEXITCODE

        $exitCode | Should Be 0
        $output | Should BeLike "*MVP 기준선 검증 통과*"
    }

    It "EditMode 또는 PlayMode 총수가 기준선보다 낮으면 실패한다" {
        $testRepo = New-MvpBaselineTestRepo -EditModeTotal 69 -PlayModeTotal 8

        $output = & powershell -ExecutionPolicy Bypass -File $scriptUnderTest -ProjectPath $testRepo 2>&1 | Out-String
        $exitCode = $LASTEXITCODE

        $exitCode | Should Be 1
        $output | Should BeLike "*기준선 미달*"
    }

    It "결과 XML이 없으면 결과 파일 누락으로 실패한다" {
        $testRepo = New-MvpBaselineTestRepo -SkipResultFiles

        $output = & powershell -ExecutionPolicy Bypass -File $scriptUnderTest -ProjectPath $testRepo 2>&1 | Out-String
        $exitCode = $LASTEXITCODE

        $exitCode | Should Be 1
        $output | Should BeLike "*결과 파일 누락*"
    }

    It "테스트 실행 스크립트가 종료코드 1을 반환하고 XML도 없으면 결과 파일 누락으로 실패한다" {
        $testRepo = New-MvpBaselineTestRepo -SkipResultFiles -RunExitCode 1

        $output = & powershell -ExecutionPolicy Bypass -File $scriptUnderTest -ProjectPath $testRepo 2>&1 | Out-String
        $exitCode = $LASTEXITCODE

        $exitCode | Should Be 1
        $output | Should BeLike "*결과 파일 누락*"
    }

    It "추적 파일이 변경된 작업트리에서는 실패한다" {
        $testRepo = New-MvpBaselineTestRepo
        "dirty" | Set-Content -Path (Join-Path $testRepo "Assets\tracked.txt") -Encoding utf8

        $output = & powershell -ExecutionPolicy Bypass -File $scriptUnderTest -ProjectPath $testRepo 2>&1 | Out-String
        $exitCode = $LASTEXITCODE

        $exitCode | Should Be 1
        $output | Should BeLike "*작업트리 오염*"
    }
}
