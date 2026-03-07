# BP-5.1 법안 12개 완성

## 목표
- `BP-5.1` 기준에 맞춰 법안 총량을 6개에서 12개로 확장하고, 샘플씬/런타임/계약 테스트가 이를 안정적으로 소비하도록 고정한다.

## Blueprint Refs
- `BP-5.1`
- `BP-6.3`
- `BP-8.1`
- `BP-8.2`

## 범위 (In/Out)
- In
  - 신규 법안 6개 에셋 추가
  - `BlueprintDataBootstrapper` 법안 생성 총량 확장
  - `LawContentContractTests` 추가
  - 샘플씬/런타임 법안 총량 회귀 테스트 보강
  - `Check-MvpBaseline` 기준선 수치 갱신
- Out
  - 법안 플래그/조건부 보정 시스템 추가
  - 신규 이벤트 체인 추가
  - 코어 시뮬레이션 규칙 변경

## 구현 단계
1. `LAW_WHARF_INSPECTION`, `LAW_WAREHOUSE_SEAL`, `LAW_GUILD_PATROL`, `LAW_PRICE_CAP`, `LAW_TAX_DEFERRAL`, `LAW_PUBLIC_WORK_GANG` 에셋을 추가했다.
2. `BlueprintDataBootstrapper`에 동일한 6개 법안 생성 항목을 추가해 수동 재생성 경로를 맞췄다.
3. `LawContentContractTests`로 법안 12개 존재, 필수 ID, 비용 유효성, ID 유일성을 고정했다.
4. `RuntimeSceneBootstrapperTests`, `SampleSceneRuntimeFlowPlayModeTests`를 확장해 런타임 법안 총량과 마지막 법안 집행 흐름을 검증했다.
5. `Check-MvpBaseline.ps1`와 관련 문서를 `EditMode 68`, `PlayMode 9` 기준으로 갱신했다.

## 테스트/검증
- EditMode
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode EditMode -ProjectPath .`
  - 결과: `total=68`, `failed=0`, `result=Passed`
- PlayMode
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode PlayMode -ProjectPath .`
  - 결과: `total=9`, `failed=0`, `result=Passed`
- 통합
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode Both -ProjectPath .`
  - 결과: EditMode `total=68`, `failed=0`; PlayMode `total=9`, `failed=0`
- MVP 잠금
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Check-MvpBaseline.ps1 -ProjectPath .`
  - 기준: EditMode `68`, PlayMode `9`

## 리스크 및 롤백
- 리스크
  - 법안 수가 늘면서 HUD의 순환 선택 길이가 길어져 개별 법안 발견성이 낮아질 수 있다.
  - 현재 법안 모델은 단순 수치 보정만 지원하므로, 청사진의 조건부 보정은 후속 작업이 필요하다.
- 롤백
  - 총량 확장이 문제를 만들면 신규 6개 에셋과 `BlueprintDataBootstrapper` 추가분만 부분 되돌린다.
  - 기준선 수치만 어긋나면 `Check-MvpBaseline`과 문서 수치만 독립적으로 되돌릴 수 있다.
