# BP-6.4 Port 체인 품질완성(분기 강화 + 회귀 고정)

## 목표
- `BP-6.4` 항만 발병 체인을 10장 존재 수준에서 끝내지 않고, 카드 분기/합류와 선택지 효과·코스트를 데이터 계약으로 고정한다.

## Blueprint Refs
- `BP-2.5`
- `BP-5.2`
- `BP-6.4`
- `BP-8.1`
- `BP-8.2`

## 범위 (In/Out)
- In
  - PortChainA 10장의 `NextCardId`를 제한 분기+합류 그래프로 고정
  - 카드별 선택지 라벨, 효과 타입/값, H/D/L 코스트 차등화
  - `RuntimeSceneBootstrapper`에 이벤트 카드 조회 접근자 추가
  - EditMode/PlayMode 회귀 테스트 추가
- Out
  - 신규 이벤트 체인(`Siege`, `Monastery`) 추가
  - 이벤트 카드 제목/본문 스키마 추가
  - 이벤트 효과 타입 추가
  - 청사진 불변 섹션(`BP-1`, `BP-2`, `BP-6`, `BP-7`) 수정

## 구현 단계
1. `BlueprintDataBootstrapper`를 카드 스펙 상수 기반 생성 구조로 전환했다.
2. PortChainA 에셋 10장을 스펙(분기/합류, 라벨, 효과, 코스트)에 맞게 동기화했다.
3. `RuntimeSceneBootstrapper`에 `EventCards` 읽기 전용 접근자를 추가했다.
4. EditMode 테스트 `PortChainContentContractTests`를 추가해 그래프/효과 계약을 고정했다.
5. PlayMode 테스트 `SampleScene_PortChain_BChoice_TransitionsToConfiguredNextCard`를 추가해 런타임 전이를 검증했다.

## 테스트/검증
- EditMode
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode EditMode -ProjectPath .`
  - 결과: `total=56`, `failed=0`, `result=Passed`
  - XML: `TestResults/editmode.xml`
- PlayMode
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode PlayMode -ProjectPath .`
  - 결과: `total=7`, `failed=0`, `result=Passed`
  - XML: `TestResults/playmode.xml`
- 통합
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode Both -ProjectPath .`
  - 결과: EditMode `total=56`, `failed=0`; PlayMode `total=7`, `failed=0`
  - XML: `TestResults/editmode.xml`, `TestResults/playmode.xml`

## 리스크 및 롤백
- 리스크
  - 분기/합류 그래프가 바뀌면서 기존 튜닝(난이도 체감)과 플레이어 선택 효율이 변동될 수 있다.
  - 샌드박스 환경에서는 `-executeMethod` 데이터 재생성 경로가 UPM IPC 오류로 실패할 수 있다.
- 롤백
  - 이벤트 체인 회귀 시 `Assets/Data/Events/PortChainA`와 `BlueprintDataBootstrapper`의 Port 스펙 상수 변경분만 부분 되돌린다.
  - 런타임 접근자 문제가 발생하면 `RuntimeSceneBootstrapper.EventCards` 노출만 제거해 기존 결선으로 복귀한다.
