# 테스트 실행 표준

## 목표
- Unity CLI 테스트를 로컬에서 일관되게 실행하고, 결과 XML/로그를 반드시 남긴다.
- 성공/실패 판정을 스크립트로 자동화해 PR 검증 근거를 표준화한다.

## Blueprint Refs
- `BP-8.1`
- `BP-8.2`

## 기본 실행 명령
- MVP 잠금 검증(권장):
  `.\tools\Check-MvpBaseline.ps1`
- 전체 테스트 실행:
  `.\tools\Run-UnityTests.ps1 -Mode Both`
- EditMode만:
  `.\tools\Run-UnityTests.ps1 -Mode EditMode`
- PlayMode만:
  `.\tools\Run-UnityTests.ps1 -Mode PlayMode`
- 사전 점검만 실행:
  `.\tools\Run-UnityTests.ps1 -PreflightOnly`
- 사전 점검 생략(긴급 우회):
  `.\tools\Run-UnityTests.ps1 -Mode Both -SkipPreflight`

## 실행 순서(표준)
1. `Preflight` 환경 점검 실행
2. `EditMode` 테스트 실행
3. `PlayMode` 테스트 실행
4. MVP 잠금이 필요하면 `Check-MvpBaseline.ps1`로 기준선과 작업트리를 함께 검증한다.

## Preflight 결과 규약
- 리포트 파일: `TestResults/preflight-YYYYMMDD-HHmmss.json`
- `Run-UnityTests.ps1` 기본 동작은 preflight 선실행이다.
- preflight 실패 시 테스트를 실행하지 않고 종료코드 `1`로 종료한다.
- preflight 전용 실행:
  `.\tools\Run-UnityTests.ps1 -PreflightOnly`

### Preflight 오류 코드
- `UNITY_PROCESS_ACTIVE`: Unity Editor 프로세스가 실행 중
- `PROJECT_LOCKED`: `Temp/UnityLockfile` 존재
- `LOCALLOW_NOT_WRITABLE`: LocalLow/Local Unity 경로 쓰기 불가
- `LICENSING_MULTI_INSTANCE`: `Unity.Licensing.Client` 다중 인스턴스

## Unity Editor 경로 규칙
- 우선순위 1: 환경변수 `UNITY_EDITOR_PATH`
- 우선순위 2: 기본 경로 `C:\Program Files\Unity\Hub\Editor\6000.3.6f1\Editor\Unity.exe`
- 직접 지정:
  `.\tools\Run-UnityTests.ps1 -Mode Both -UnityEditorPath "C:\Program Files\Unity\Hub\Editor\6000.3.6f1\Editor\Unity.exe"`

## 결과 파일 규약
- EditMode XML: `TestResults/editmode.xml`
- EditMode 로그: `TestResults/editmode.log`
- PlayMode XML: `TestResults/playmode.xml`
- PlayMode 로그: `TestResults/playmode.log`
- `TestResults/`, `UserSettings/`는 로컬 산출물이므로 저장소 추적 대상이 아니다.

## MVP 잠금 기준
- 명령:
  `.\tools\Check-MvpBaseline.ps1`
- 성공 조건:
  - EditMode `total >= 68`, `failed = 0`
  - PlayMode `total >= 9`, `failed = 0`
  - 결과 XML 파싱 성공
  - `git status --short` 기준 허용되지 않은 추적 변경 없음
- 실패 원인 분류:
  - `테스트 실패`
  - `기준선 미달`
  - `결과 파일 누락`
  - `작업트리 오염`

## 성공 판정(엄격 모드)
- 아래 조건을 모두 만족해야 성공으로 간주한다.
  - 결과 XML 파일이 생성됨
  - `test-run.total >= 1`
  - `test-run.failed == 0`
- 스크립트 종료코드:
  - `0`: 성공
  - `1`: 환경/결과 검증 오류(XML 없음, 파싱 실패, 테스트 0건 등)
  - `2`: 테스트 실패

## 트러블슈팅
- `-runTests` 실행 시 `-quit`를 함께 쓰면 테스트가 시작되기 전에 종료될 수 있다.
- 표준 스크립트는 `-quit`를 사용하지 않는다.
- preflight 실패 시 먼저 Unity Editor를 완전히 종료하고 다시 점검한다.
- 로그 확인:
  - `Running tests for ExecutionSettings with details:` 문자열 존재 여부
  - `Test run completed.` 문자열 존재 여부
- XML 미생성 시 아래 패턴을 우선 확인한다.
  - `Failed to acquire global mutex Unity-LicenseClient-`
  - `Could not establish a connection with the Unity Package Manager`
