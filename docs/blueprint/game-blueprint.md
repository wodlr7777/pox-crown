# 게임 청사진 (Game Blueprint)

## 문서 정보
- 상태: `Active`
- 버전: `v0.1`
- 기준일: `2026-02-26`
- 목적: 이 문서는 본 프로젝트의 단일 기획 기준이며, 구현/테스트/PR 판단의 1차 근거로 사용한다.

## 사용 규칙
- 모든 작업 계획 문서와 PR은 `Blueprint Refs` 항목에 관련 섹션 ID를 반드시 명시한다.
- 구현이 본 문서와 충돌하면 구현을 우선하지 않고, `docs/blueprint/change-control.md` 절차를 먼저 따른다.

## BP-0. One-liner
중세 서유럽, 역병 대응이 경제·치안·정치 정당성을 동시에 태우는 현실적 공포 그랜드 전략.

## BP-1. Tone Rules (Non-negotiable)
- BP-1.1 초자연/저주/악마는 사실로 확정하지 않는다.
- BP-1.2 무피해 최적해 금지: 모든 대응은 `H/D/L` 중 최소 1개를 반드시 소모한다.
- BP-1.3 공포의 원인은 정보 불확실성, 경제/치안 붕괴, 격리/희생 딜레마로 한정한다.

## BP-2. Core Loop (Weekly Tick)
- BP-2.1 유입(무역/군대/순례/난민)으로 `Infection Pressure`를 반영한다.
- BP-2.2 지역 확산(밀도/집회/순응도)으로 질병 상태 전이를 계산한다.
- BP-2.3 억제(격리/치료/매장/감시)로 확산 계수를 조정한다.
- BP-2.4 `H/D/L` 및 경제 지표를 갱신한다.
- BP-2.5 이벤트 카드(체인/플래그 기반)를 처리한다.

## BP-3. Domain Model

### BP-3.1 Province 엔터티
- 인구: 4개 계층(Strata)
- 환경: `Urbanization/Density`, `Sanitation`, `Trade Exposure`, `Mobility`
- 질병 상태: `Suspected -> Outbreak -> Spread -> Peak -> Decline -> Residual`
- 지표: `InfectionPressure(0-100)`, `EstimatedCases(range)`, `Mortality`, `Immunity`, `Compliance`
- 수용력(1k당): `IsolationBeds`, `CareCapacity`, `BurialCapacity`

## BP-4. UI Contract
- BP-4.1 Map Modes
  - 위험도 예측
  - 추정 감염자(범위)
  - 전염 경로
  - 수용력
  - 순응도/치안
  - 경제 타격
- BP-4.2 Tooltip
  - "왜 위험한지" 기여도 상위 `N`개를 표시한다.
  - 각 항목은 항목명, 수치, 합계를 포함한다.

## BP-5. Data-driven Content
- BP-5.1 Laws: 총 12개, 테이블 수치 + 플래그 + 조건부 보정으로 정의한다.
- BP-5.2 Event Chains
  - `Port` 10장
  - `Siege` 10장
  - `Monastery` 10장
  - 카드 구조: `트리거/선택/효과/다음`

## BP-6. MVP Scope (v0.1)
- BP-6.1 Province 20개 고정 맵
- BP-6.2 주간 틱 시뮬레이션 1사이클(루머 -> 사후청산)
- BP-6.3 법안 6개 우선 구현
- BP-6.4 항만 발병 체인 10장 우선 구현
- BP-6.5 맵모드 2개 + 툴팁 기여도 우선 구현

## BP-7. Out of Scope (for now)
- BP-7.1 복잡한 전투
- BP-7.2 멀티플레이
- BP-7.3 과도한 역학 시뮬레이션

## BP-8. 완료 판정 기준
- BP-8.1 신규 기능 PR은 최소 1개 이상의 `Blueprint Refs`를 포함해야 한다.
- BP-8.2 MVP 외 확장은 `BP-6`, `BP-7` 기준으로 명시적 승인 없이는 진행하지 않는다.
