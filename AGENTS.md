# Repository Guidelines

## 프로젝트 구조 및 모듈 구성
이 저장소는 Unity 6 기반 프로젝트(URP 2D 템플릿)입니다. 게임플레이 및 도구 코드는 `Assets/` 아래에 두고, 런타임 코드와 테스트 코드는 분리해서 관리하세요.

- `Assets/Scenes/`: 플레이 가능한 씬(현재 `SampleScene.unity`)
- `Assets/Settings/`: 렌더 파이프라인 및 씬 템플릿 에셋
- `Assets/Scripts/`: 운영용 C# 스크립트 위치(필요 시 생성)
- `Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/`: Unity Test Framework 테스트
- `Packages/manifest.json`: 패키지 의존성 정의
- `ProjectSettings/`: 엔진/프로젝트 설정(추적 대상)
- `Library/`, `Temp/`, `Logs/`, `UserSettings/`: 생성/로컬 데이터이므로 수동 수정 금지

## 빌드, 테스트, 개발 명령어
Unity Editor `6000.3.6f1` 사용을 기준으로 합니다 (`ProjectSettings/ProjectVersion.txt` 참고).

- 프로젝트 열기:
  `& "C:\Program Files\Unity\Hub\Editor\6000.3.6f1\Editor\Unity.exe" -projectPath .`
- EditMode 테스트 실행:
  `& "C:\Program Files\Unity\Hub\Editor\6000.3.6f1\Editor\Unity.exe" -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults TestResults/editmode.xml -logFile TestResults/editmode.log`
- PlayMode 테스트 실행:
  `& "C:\Program Files\Unity\Hub\Editor\6000.3.6f1\Editor\Unity.exe" -batchmode -nographics -projectPath . -runTests -testPlatform PlayMode -testResults TestResults/playmode.xml -logFile TestResults/playmode.log`
- 권장 통합 실행(엄격 판정):
  `.\tools\Run-UnityTests.ps1 -Mode Both`

## 코딩 스타일 및 네이밍 규칙
- 언어: C# (Unity 스크립트)
- 들여쓰기: 공백 4칸, UTF-8 인코딩
- 네이밍: 클래스/메서드/프로퍼티는 `PascalCase`, 로컬 변수/파라미터는 `camelCase`, private serialized 필드는 `_camelCase`
- MonoBehaviour는 파일당 하나만 두고, 파일명과 클래스명을 일치시킵니다.
- 씬 전용 결선 코드는 최소화하고, 재사용 가능한 컴포넌트/서비스로 로직을 분리하세요.

## 테스트 가이드라인
- 프레임워크: Unity Test Framework (`com.unity.test-framework`)
- 빠른 단위 성격 테스트는 `EditMode`, 씬/런타임 동작 테스트는 `PlayMode`에 배치합니다.
- 테스트 파일명: `FeatureNameTests.cs`
- 테스트 메서드 패턴: `MethodName_State_ExpectedResult`
- 신규 게임플레이 로직은 머지 전에 최소 1개 이상의 EditMode 테스트를 포함하세요.

## 커밋 및 Pull Request 가이드라인
- Conventional Commits를 사용하세요: `feat:`, `fix:`, `chore:`, `docs:`, `test:`, `refactor:`
- 커밋은 단일 목적 중심으로 유지하고, 관련 없는 변경을 섞지 않습니다.
- 작업 완료 후 변경사항을 커밋하고 원격 저장소에 push하세요.
- PR에는 변경 요약, 테스트 근거(명령어 + 결과), 씬/UI 변경 시 스크린샷 또는 영상을 포함하세요.
- 이슈/작업 ID가 있으면 PR에 연결하세요.

## 보안 및 설정 팁
- 비밀 정보, 로컬 머신 전용 경로, 인증 정보는 커밋하지 마세요.
- Unity 버전은 `ProjectVersion.txt`와 일치시켜 유지하세요.
- `Packages/manifest.json` 변경 시 PR 설명에 변경 이유를 함께 기록하세요.

## 청사진 우선 개발 규칙
- 프로젝트의 단일 기준 청사진은 `docs/blueprint/game-blueprint.md`입니다.
- 모든 작업 계획 문서와 PR에는 `Blueprint Refs`로 관련 섹션 ID(`BP-x`, `BP-x.y`)를 반드시 명시하세요.
- 구현 내용이 청사진과 충돌하면, 구현을 강행하지 말고 먼저 `docs/blueprint/change-control.md` 절차로 청사진 변경 승인부터 진행하세요.
- `BP-1`, `BP-2`, `BP-6`, `BP-7`은 불변 섹션이므로 임의 수정 금지입니다.

## 공통
- 모든 주석 , 로깅 , 문서작성은 한국어로 하세요.
