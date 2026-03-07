# HUD 장부형 리디자인

## 목표
- 자동 생성 개발용 HUD를 중세 장부/양피지 톤의 씬 HUD로 전환해, 같은 기능을 유지하면서도 가독성과 게임 느낌을 높인다.

## Blueprint Refs
- `BP-4.2`
- `BP-6.3`
- `BP-6.4`
- `BP-6.5`
- `BP-8.1`
- `BP-8.2`

## 범위 (In/Out)
- In
  - `RuntimeHudPresenter`를 참조 기반 바인더로 전환
  - `RuntimeSceneBootstrapper`의 HUD 프리팹 인스턴스화 경로 추가
  - 장부형 HUD 프리팹/스프라이트 생성 스크립트 추가
  - HUD 결선/회귀 테스트 추가
  - `BP-8` 기준선 수치 갱신
- Out
  - 맵 노드 레이아웃 변경
  - TMP 도입
  - 외부 폰트/상용 아트 import

## 구현 단계
1. `RuntimeHudPresenter`는 `_autoBuildUi=false` 기본값과 직렬화 참조 검증을 갖는 바인더 구조로 바꿨다.
2. `RuntimeSceneBootstrapper`는 `Resources/UI/RuntimeHudRoot.prefab`를 우선 로드하고, 없을 때만 개발용 fallback을 허용하도록 바꿨다.
3. `RuntimeHudPrefabBuilder`를 추가해 장부형 HUD 프리팹과 `HudParchment`, `HudWood`, `HudButton`, `HudButtonActive` 스프라이트를 생성하도록 했다.
4. EditMode 테스트로 누락 참조 실패와 prefab 기반 presenter 인스턴스화를 고정했다.
5. PlayMode 테스트로 HUD 경유 법안 순환/집행과 기존 이벤트/툴팁 흐름이 유지되는지 확인했다.
6. `Check-MvpBaseline.ps1`와 관련 문서를 `EditMode 71`, `PlayMode 9` 기준으로 갱신했다.

## 테스트/검증
- EditMode
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode EditMode -ProjectPath .`
  - 결과: `total=71`, `failed=0`, `result=Passed`
- PlayMode
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode PlayMode -ProjectPath .`
  - 결과: `total=9`, `failed=0`, `result=Passed`
- HUD 생성
  - 명령: `Unity.exe -batchmode -nographics -projectPath . -executeMethod PoxAndCrown.Editor.RuntimeHudPrefabBuilder.GenerateRuntimeHud`
  - 결과: `RuntimeHudRoot.prefab`, `HudSkin/*.png` 생성
- MVP 잠금
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Check-MvpBaseline.ps1 -ProjectPath .`
  - 기준: EditMode `71`, PlayMode `9`

## 리스크 및 롤백
- 리스크
  - 내장 폰트 기반이어서 분위기 개선 폭이 패널/색/레이아웃 중심에 묶인다.
  - 씬 HUD 프리팹 참조가 끊기면 즉시 초기화 실패로 드러난다.
- 롤백
  - 문제가 생기면 HUD 프리팹 로드 경로와 `RuntimeHudPresenter` fallback만 되돌려 기존 자동 생성 HUD로 복구할 수 있다.
