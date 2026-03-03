# MVP 결정성 안정화

## 목표
- 동일 초기 상태와 동일 시드/선택 입력에서 주간 시뮬레이션 결과가 재현 가능하도록 결정성 게이트를 고정한다.

## Blueprint Refs
- `BP-2.5`
- `BP-4.2`
- `BP-6.2`
- `BP-6.4`
- `BP-6.5`
- `BP-8.1`
- `BP-8.2`

## 범위 (In/Out)
- In
  - EditMode 리플레이 스냅샷 기반 결정성 테스트 추가
  - PlayMode 단일 리플레이 다이제스트 일치 테스트 추가
  - 기여도 동률 정렬의 결정성 tie-breaker 고정
- Out
  - 신규 법안/이벤트 체인/맵모드 콘텐츠 확장
  - 청사진 불변 섹션(`BP-1`, `BP-2`, `BP-6`, `BP-7`) 변경

## 구현 단계
1. 결정성 스냅샷/리플레이 헬퍼를 EditMode 테스트 어셈블리에 추가했다.
   - `DeterministicStateSnapshot`: 게임 상태를 정규화된 문자열로 직렬화
   - `DeterministicReplayRunner`: 시드/선택 시퀀스로 주간 리플레이 실행
2. EditMode 결정성 게이트 테스트를 추가했다.
   - 동일 시드/선택 리플레이 2회 결과 일치
   - 시드 1개 변경 시 결과 불일치
3. 런타임 정렬 결정성을 보강했다.
   - `RiskContributionCalculator`: 절대값 정렬 후 `StringComparer.Ordinal`로 키 tie-breaker 적용
4. PlayMode 단일 게이트를 추가했다.
   - 동일 시드 시퀀스 리플레이 다이제스트 일치 검증

## 테스트/검증
- RED 확인(신규 테스트 직후):
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode EditMode -ProjectPath .`
  - 결과: `total=34`, `failed=1` (`RiskContributionCalculatorTests.GetTopContributors_AbsoluteTie_UsesNameOrdinalOrder`)
  - XML: `TestResults/editmode.xml`
- GREEN 확인(런타임 수정 후):
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode EditMode -ProjectPath .`
  - 결과: `total=34`, `failed=0`
  - XML: `TestResults/editmode.xml`
- PlayMode 검증:
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode PlayMode -ProjectPath .`
  - 결과: `total=4`, `failed=0`
  - XML: `TestResults/playmode.xml`
- 통합 검증:
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode Both -ProjectPath .`
  - 결과: EditMode `total=34`, `failed=0`; PlayMode `total=4`, `failed=0`
  - XML: `TestResults/editmode.xml`, `TestResults/playmode.xml`

## 리스크 및 롤백
- 리스크
  - Unity 프로세스가 남아 있으면 preflight에서 `UNITY_PROCESS_ACTIVE`, `PROJECT_LOCKED`로 차단될 수 있다.
  - 스냅샷 포맷 변경 시 과거 기준 문자열과 직접 비교가 깨질 수 있다.
- 롤백
  - 정렬 회귀가 발생하면 `RiskContributionCalculator`의 tie-breaker 변경분만 되돌려 기존 정렬로 복구한다.
  - 결정성 테스트가 과도하게 엄격하면 스냅샷 필드 범위를 축소해 단계적으로 게이트를 재설정한다.
