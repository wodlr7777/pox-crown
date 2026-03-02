# BP-6 설계 마감 문서

## 목표
- BP-6.1~BP-6.5 구현 시 의사결정 공백이 없도록 인터페이스, 데이터 계약, 검증 기준을 고정한다.

## Blueprint Refs
- `BP-2`
- `BP-3.1`
- `BP-4.1`
- `BP-4.2`
- `BP-5.1`
- `BP-5.2`
- `BP-6.1`
- `BP-6.2`
- `BP-6.3`
- `BP-6.4`
- `BP-6.5`
- `BP-8`

## 범위 (In/Out)
- In
  - 주간 틱 경계 인터페이스(`IWeeklyPhaseSystem`) 기반 실행 흐름
  - 이벤트 수동 선택 대기 상태/해소 상태 계약
  - 위험도/수용력 맵모드 계산 규칙 고정
  - BP-6 콘텐츠 생성 자동화(법안 6, Port 카드 10, Province 20)
- Out
  - BP-7 범위(복잡 전투, 멀티플레이, 과도한 역학 세분화)

## 구현 단계
1. `WeeklyTickPipeline`에 이벤트 선택 대기 차단 로직과 선택 해소 API를 추가한다. (`BP-2`, `BP-6.2`, `BP-6.4`)
2. `EventRuntimeState`, `EventEngine`에 `PendingCardId/PendingChoices/IsAwaitingChoice` 계약을 추가한다. (`BP-2.5`, `BP-5.2`, `BP-6.4`)
3. `IWeeklyPhaseSystem` 경계를 도입해 주간 페이즈 실행 책임을 명확히 분리한다. (`BP-2`, `BP-6.2`)
4. `ProvinceViewBinder.CalculateCapacityScore`에 수용력 가중합 공식을 고정한다. (`BP-4.1`, `BP-6.5`)
5. `BlueprintDataBootstrapper`로 BP-6 콘텐츠 에셋 생성을 자동화한다. (`BP-5.1`, `BP-5.2`, `BP-6.1`, `BP-6.3`, `BP-6.4`)
6. EditMode/PlayMode 테스트를 이벤트 수동 선택 흐름에 맞게 갱신한다. (`BP-8`)

## 테스트/검증
- EditMode
  - `EventChoiceRequiredTests`: 선택 대기 중 틱 차단, 선택 해소 후 다음 카드 대기 검증
  - `CapacityMapModeScoreTests`: 수용력 가중합 정규화 검증
  - `PortEventChainTests`: 4주 연속 카드 해소 검증
- PlayMode
  - `VerticalSliceFlowPlayModeTests`: 3주 진행 시 이벤트 선택 포함 종단 흐름 검증

## 리스크 및 롤백
- 리스크
  - Unity CLI 환경에서 테스트 실행 로그 출력이 불안정할 수 있다.
  - 데이터 생성 메뉴는 실행 전까지 에셋을 만들지 않으므로 초기 씬 결선이 비어 있을 수 있다.
- 롤백
  - 이벤트 선택 게이트가 문제를 만들면 `WeeklyTickPipeline.ResolvePendingEventChoice` 호출 경로만 분리해 임시 자동 선택 전략으로 되돌린다.
  - 데이터 생성 결과가 의도와 다르면 `Assets/Data` 하위만 삭제 후 메뉴를 재실행한다.
