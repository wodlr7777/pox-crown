# BP-4.1 맵모드 6종 완성과 클릭형 툴팁 전환

## 목표
- `BP-4.1`의 맵모드를 2종에서 6종으로 확장하고, `BP-4.2` 툴팁 대상을 최고 위험 자동 선택에서 지도 선택 기반으로 전환한다.

## Blueprint Refs
- `BP-4.1`
- `BP-4.2`
- `BP-6.5`
- `BP-8.1`
- `BP-8.2`

## 범위 (In/Out)
- In
  - `MapMode`를 6개(`Risk`, `Capacity`, `EstimatedCases`, `TransmissionRoute`, `ComplianceOrder`, `EconomicImpact`)로 확장
  - `ProvinceViewBinder`에 신규 맵모드 점수식과 색상 규칙 추가
  - `RuntimeProvinceMapView`에 선택 상태(`SelectedProvinceId`)와 선택 API(`TrySelectProvince`) 추가
  - `RuntimeHudPresenter`를 선택 지역 툴팁 표시 방식으로 전환
  - EditMode/PlayMode 테스트 확장
- Out
  - 신규 법안/이벤트 체인 콘텐츠 추가
  - 청사진 불변 섹션(`BP-1`, `BP-2`, `BP-6`, `BP-7`) 변경

## 구현 단계
1. `MapModeController`에 4개 신규 모드와 전환 메서드를 추가했다.
2. `ProvinceViewBinder`에 모드별 점수식(휴리스틱 정규화)과 색상 축(위험 축/회복 축)을 추가했다.
3. `RuntimeProvinceMapView`에 기본 선택값, 유효성 검증 선택 API, 바인더 클릭 이벤트 연동을 추가했다.
4. `RuntimeHudPresenter`에 6개 모드 버튼을 배치하고 툴팁 대상을 `SelectedProvinceId` 기준으로 변경했다.
5. `RuntimeSceneBootstrapper`에 PlayMode 검증용 접근자(`MapModeController`, `HudPresenter`)를 노출했다.
6. EditMode/PlayMode 테스트를 맵모드/선택형 툴팁 계약에 맞게 확장했다.

## 테스트/검증
- EditMode:
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode EditMode -ProjectPath .`
  - 결과: `total=46`, `failed=0`, `result=Passed`
  - XML: `TestResults/editmode.xml`
- PlayMode:
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode PlayMode -ProjectPath .`
  - 결과: `total=5`, `failed=0`, `result=Passed`
  - XML: `TestResults/playmode.xml`
- 통합:
  - 명령: `powershell -ExecutionPolicy Bypass -File .\tools\Run-UnityTests.ps1 -Mode Both -ProjectPath .`
  - 결과: EditMode `total=46`, `failed=0`; PlayMode `total=5`, `failed=0`
  - XML: `TestResults/editmode.xml`, `TestResults/playmode.xml`

## 리스크 및 롤백
- 리스크
  - 씬 카메라/콜라이더 구성이 다를 경우 실제 마우스 클릭 경로가 불안정할 수 있다.
  - HUD 레이아웃 확장(버튼 6개)으로 저해상도에서 UI 가독성이 떨어질 수 있다.
- 롤백
  - 선택형 툴팁 문제가 발생하면 `RuntimeHudPresenter.ResolveTooltipTargetProvince`를 이전 최고 위험 자동 선택 로직으로 되돌린다.
  - 맵모드 확장 문제가 발생하면 `MapMode` 신규 분기와 버튼만 부분 롤백해 `Risk/Capacity` 2모드로 즉시 복구한다.
