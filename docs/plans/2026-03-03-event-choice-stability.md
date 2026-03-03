# 이벤트 선택 흐름 안정화

## 목표
- PORT 이벤트 체인 완료 후 동일 체인이 재발동하지 않도록 런타임 상태 계약을 고정하고 회귀 테스트를 강화한다.

## Blueprint Refs
- `BP-2.5`
- `BP-5.2`
- `BP-6.2`
- `BP-6.4`
- `BP-8.1`
- `BP-8.2`

## 범위 (In/Out)
- In
  - `EventRuntimeState`에 완료 체인 추적 계약 추가
  - `EventEngine`에 체인 종결 시 완료 처리 및 PORT 체인 재발동 차단
  - EditMode/PlayMode 테스트 추가로 상태 전이 회귀 방지
- Out
  - 신규 이벤트 체인/법안 데이터 추가
  - UI/맵모드 기능 확장
  - 청사진 불변 섹션(`BP-1`, `BP-2`, `BP-6`, `BP-7`) 변경

## 구현 단계
1. 실패 테스트 추가
   - `PortEventChainTests`: 체인 완료 후 다음 주 재발동 금지 검증
   - `EventEngineEdgeCaseTests`: 완료 체인 재트리거 방지 검증
   - `VerticalSliceFlowPlayModeTests`: 런타임 흐름에서 완료 후 신규 선택 대기 미생성 검증
2. 런타임 최소 수정
   - `EventRuntimeState`: `CompletedChainIds`, `IsChainCompleted`, `MarkChainCompleted` 추가
   - `EventEngine`: 종결 선택지 처리 시 체인 완료 기록, `PORT_CHAIN_A` 재발동 차단
3. 전체 검증
   - `Run-UnityTests.ps1` 기준 EditMode/PlayMode 모두 통과 확인

## 테스트/검증
- 실행 명령:
  - `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode EditMode -ProjectPath .`
  - `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode Both -ProjectPath .`
- 결과 XML:
  - EditMode: `TestResults/editmode.xml` (`total=31`, `failed=0`)
  - PlayMode: `TestResults/playmode.xml` (`total=3`, `failed=0`)

## 리스크 및 롤백
- 리스크
  - Unity Editor가 실행 중이면 preflight에서 `UNITY_PROCESS_ACTIVE`, `PROJECT_LOCKED`로 테스트가 차단될 수 있다.
- 롤백
  - 재발동 차단 로직이 문제를 일으키면 `EventEngine.TryTriggerPortChain`의 완료 체인 조건만 되돌려 기존 동작으로 즉시 복구한다.

