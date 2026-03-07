# BP-6 MVP 플레이 피드백 완성

## 목표
- 샘플씬에서 `법안 집행`, `주간 진행`, `이벤트 선택` 결과를 HUD와 툴팁만 보고 이해할 수 있도록 전달 계층을 완성한다.

## Blueprint Refs
- `BP-2.4`
- `BP-2.5`
- `BP-4.2`
- `BP-6.2`
- `BP-6.3`
- `BP-6.4`
- `BP-6.5`
- `BP-8.1`
- `BP-8.2`

## 범위 (In/Out)
- In
  - `WeekControlPanel` 상세 결과 계약(`성공 여부`, `사유 코드`, `한국어 메시지`) 추가
  - `WeekOutcomeSummary` 도입 및 주간 결과 요약 노출
  - `RuntimeHudPresenter`에 최근 행동 결과/주간 요약 피드백 블록 추가
  - `ProvinceTooltipPresenter`에 상태 요약 + 위험 기여도 동시 표시
  - EditMode/PlayMode 회귀 테스트 확장
- Out
  - 신규 이벤트 체인 추가
  - 법안 12개 확장
  - 이벤트 카드 제목/본문 시스템 추가
  - 코어 수치 재튜닝
  - 청사진 불변 섹션 수정

## 구현 내용
1. `WeekControlFeedback` 타입을 추가해 `WeekControlActionCode`, `WeekControlActionResult`, `WeekAdvanceResult`, `WeekOutcomeSummary` 계약을 고정했다.
2. `WeekControlPanel`에 `TryNextWeekDetailed`, `TryActivateLawDetailed`, `TrySelectEventChoiceDetailed`를 추가하고 기존 `bool` API는 호환 래퍼로 유지했다.
3. 이벤트 선택 실패를 `자원 부족`, `잘못된 선택지`, `정의 오류`로 구분하고, 선택 해소 후 마지막 주간 요약의 이벤트 상태를 즉시 동기화하도록 보정했다.
4. `RuntimeHudPresenter`에 `최근 행동 결과`, `주간 요약`, `이벤트 상태` 노출 프로퍼티와 텍스트 블록을 추가했다.
5. `ProvinceTooltipPresenter`에 질병 단계, Infection Pressure, 추정 감염자, 순응도, 수용력 정보를 추가했다.
6. EditMode/PlayMode 테스트를 확장해 상세 결과 계약, 선택 후 요약 동기화, HUD 텍스트 노출을 고정했다.

## 테스트/검증
- EditMode
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode EditMode -ProjectPath .`
  - 결과: `total=63`, `failed=0`, `result=Passed`
- PlayMode
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode PlayMode -ProjectPath .`
  - 결과: `total=8`, `failed=0`, `result=Passed`
- 통합
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode Both -ProjectPath .`
  - 결과: EditMode `total=63`, `failed=0`; PlayMode `total=8`, `failed=0`

## 리스크 및 메모
- 이벤트 선택 실패 사유는 현재 예외 메시지 기반으로 분기하므로, 하위 예외 메시지가 바뀌면 상세 코드 분기 테스트가 먼저 깨지게 유지한다.
- HUD는 자동 생성 UI를 계속 사용하므로, 실제 아트/UI 교체 전까지는 기능 전달 우선 상태다.
