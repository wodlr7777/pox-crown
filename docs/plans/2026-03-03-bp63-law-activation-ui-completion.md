# BP-6.3 법안 집행 UI/런타임 연결 완료

## 목표
- 샘플씬 런타임에서 플레이어가 법안을 직접 선택/집행하고, H/D/L 소모 및 활성 상태가 즉시 확인되도록 `BP-6.3` 흐름을 완성한다.

## Blueprint Refs
- `BP-2.4`
- `BP-5.1`
- `BP-6.3`
- `BP-8.1`
- `BP-8.2`

## 범위 (In/Out)
- In
  - `WeekControlPanel`에 법안 목록 노출 및 집행 API 추가
  - `RuntimeSceneBootstrapper`에서 법안 정의를 런타임 컨트롤 패널에 전달
  - `RuntimeHudPresenter`에 법안 선택/집행/활성 상태 표시 UI 추가
  - EditMode/PlayMode 테스트 추가 및 갱신
- Out
  - 신규 법안 데이터 추가(총량 변경)
  - 이벤트 체인 규칙 변경
  - 청사진 불변 섹션(`BP-1`, `BP-2`, `BP-6`, `BP-7`) 수정

## 구현 단계
1. `WeekControlPanel`에 `AvailableLaws`, `Initialize(..., availableLaws)`, `ActivateLaw(lawId)`를 추가했다.
2. `RuntimeSceneBootstrapper.InitializeRuntime()`에서 `_lawDefinitions`를 `WeekControlPanel` 초기화 인자로 전달했다.
3. `RuntimeHudPresenter`에 법안 선택 텍스트, 이전/다음/집행 버튼, 활성 법안 목록 텍스트를 추가했다.
4. EditMode 테스트(`WeekControlPanelLawActivationTests`)로 법안 집행 계약(미초기화/미존재/자원부족/정상/중복)을 고정했다.
5. PlayMode 테스트(`SampleScene_ActivateLaw_UpdatesHdlAndHud`)로 샘플씬에서 집행 후 HUD/자원 반영 및 주간 소모를 검증했다.

## 테스트/검증
- EditMode
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode EditMode -ProjectPath .`
  - 결과: `total=52`, `failed=0`, `result=Passed`
  - XML: `TestResults/editmode.xml`
- PlayMode
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode PlayMode -ProjectPath .`
  - 결과: `total=6`, `failed=0`, `result=Passed`
  - XML: `TestResults/playmode.xml`
- 통합
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode Both -ProjectPath .`
  - 결과: EditMode `total=52`, `failed=0`; PlayMode `total=6`, `failed=0`
  - XML: `TestResults/editmode.xml`, `TestResults/playmode.xml`

## 리스크 및 롤백
- 리스크
  - HUD 패널 높이 증가로 저해상도 화면에서 하단 정보 가시성이 떨어질 수 있다.
  - 법안 집행 실패(자원 부족/중복) 사유를 현재는 버튼 상태가 아니라 텍스트 상태로만 간접 확인한다.
- 롤백
  - UI 회귀 시 `RuntimeHudPresenter`의 법안 UI 블록만 제거해 기존 HUD 배치로 즉시 복귀한다.
  - 집행 경로 문제가 발생하면 `WeekControlPanel.ActivateLaw` 추가분만 되돌려 기존 주간 진행 루프로 복구한다.
