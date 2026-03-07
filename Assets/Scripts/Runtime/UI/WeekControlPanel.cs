using System;
using System.Collections.Generic;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Simulation;
using UnityEngine;

namespace PoxAndCrown.Runtime.UI
{
    public class WeekControlPanel : MonoBehaviour
    {
        private readonly struct ProvinceSnapshot
        {
            public ProvinceSnapshot(string provinceId, string displayName, DiseasePhase phase, int infectionPressure)
            {
                ProvinceId = provinceId ?? string.Empty;
                DisplayName = displayName ?? string.Empty;
                Phase = phase;
                InfectionPressure = infectionPressure;
            }

            public string ProvinceId { get; }

            public string DisplayName { get; }

            public DiseasePhase Phase { get; }

            public int InfectionPressure { get; }
        }

        [SerializeField] private int _seedBase = 1000;

        private readonly List<LawDefinitionSO> _availableLaws = new List<LawDefinitionSO>();
        private WeeklyTickPipeline _pipeline;
        private GameState _state;

        public bool IsInitialized => _pipeline != null && _state != null;

        public GameState CurrentState => _state;

        public IReadOnlyList<LawDefinitionSO> AvailableLaws => _availableLaws;

        public WeekControlActionResult LastActionResult { get; private set; }

        public WeekOutcomeSummary LastWeekOutcomeSummary { get; private set; }

        public void Initialize(WeeklyTickPipeline pipeline, GameState state)
        {
            Initialize(pipeline, state, null);
        }

        public void Initialize(
            WeeklyTickPipeline pipeline,
            GameState state,
            IReadOnlyList<LawDefinitionSO> availableLaws)
        {
            _pipeline = pipeline;
            _state = state;
            SyncAvailableLaws(availableLaws);
        }

        public bool NextWeek()
        {
            return TryNextWeekDetailed().Succeeded;
        }

        public WeekAdvanceResult TryNextWeekDetailed()
        {
            if (!IsInitialized)
            {
                return StoreAdvanceFailure(
                    WeekControlActionCode.NotInitialized,
                    "주간 진행을 할 수 없습니다. 컨트롤 패널이 초기화되지 않았습니다.");
            }

            if (_state.EventState.IsAwaitingChoice)
            {
                return StoreAdvanceFailure(
                    WeekControlActionCode.ChoicePending,
                    "이벤트 선택을 먼저 완료해야 다음 주로 진행할 수 있습니다.");
            }

            int weekBefore = _state.Week;
            int hBefore = _state.Hdl.H;
            int dBefore = _state.Hdl.D;
            int lBefore = _state.Hdl.L;
            int completedChainCountBefore = _state.EventState.CompletedChainIds.Count;
            Dictionary<string, ProvinceSnapshot> snapshots = CaptureProvinceSnapshots(_state.Provinces);

            _pipeline.Tick(_state, _seedBase + _state.Week);

            WeekOutcomeSummary summary = BuildWeekOutcomeSummary(
                snapshots,
                weekBefore,
                hBefore,
                dBefore,
                lBefore,
                completedChainCountBefore);
            LastWeekOutcomeSummary = summary;

            string message = $"다음 주로 진행했습니다. {weekBefore}주 -> {_state.Week}주";
            LastActionResult = new WeekControlActionResult(true, WeekControlActionCode.Success, message);
            return new WeekAdvanceResult(true, WeekControlActionCode.Success, message, summary);
        }

        public bool SelectEventChoice(string choiceId)
        {
            return TrySelectEventChoiceDetailed(choiceId).Succeeded;
        }

        public WeekControlActionResult TrySelectEventChoiceDetailed(string choiceId)
        {
            if (!IsInitialized)
            {
                return StoreActionFailure(
                    WeekControlActionCode.NotInitialized,
                    "이벤트 선택을 적용할 수 없습니다. 컨트롤 패널이 초기화되지 않았습니다.");
            }

            if (!_state.EventState.IsAwaitingChoice)
            {
                return StoreActionFailure(
                    WeekControlActionCode.NoPendingChoice,
                    "현재 선택 가능한 이벤트가 없습니다.");
            }

            if (string.IsNullOrWhiteSpace(choiceId))
            {
                return StoreActionFailure(
                    WeekControlActionCode.InvalidChoice,
                    "이벤트 선택지를 확인할 수 없습니다.");
            }

            try
            {
                bool resolved = _pipeline.ResolvePendingEventChoice(_state, choiceId);
                if (!resolved)
                {
                    return StoreActionFailure(
                        WeekControlActionCode.InvalidDefinition,
                        "이벤트 정의가 올바르지 않아 선택을 적용할 수 없습니다.");
                }
            }
            catch (InvalidOperationException exception)
            {
                return ClassifyEventChoiceFailure(exception);
            }

            SyncLastWeekOutcomeSummaryEventState();
            string message = $"이벤트 선택을 적용했습니다. 선택지: {choiceId}";
            LastActionResult = new WeekControlActionResult(true, WeekControlActionCode.Success, message);
            return LastActionResult;
        }

        public bool ActivateLaw(string lawId)
        {
            return TryActivateLawDetailed(lawId).Succeeded;
        }

        public WeekControlActionResult TryActivateLawDetailed(string lawId)
        {
            if (!IsInitialized)
            {
                return StoreActionFailure(
                    WeekControlActionCode.NotInitialized,
                    "법안을 집행할 수 없습니다. 컨트롤 패널이 초기화되지 않았습니다.");
            }

            if (string.IsNullOrWhiteSpace(lawId))
            {
                return StoreActionFailure(
                    WeekControlActionCode.UnknownLaw,
                    "법안 ID가 비어 있어 집행할 수 없습니다.");
            }

            LawDefinitionSO selectedLaw = FindLawById(lawId);
            if (selectedLaw == null)
            {
                return StoreActionFailure(
                    WeekControlActionCode.UnknownLaw,
                    $"법안 {lawId} 를 찾을 수 없습니다.");
            }

            if (IsLawAlreadyActive(lawId))
            {
                return StoreActionFailure(
                    WeekControlActionCode.AlreadyActive,
                    $"법안 {selectedLaw.DisplayName} 은(는) 이미 활성 상태입니다.");
            }

            if (!selectedLaw.WeeklyHdlCost.IsAnyPositive())
            {
                return StoreActionFailure(
                    WeekControlActionCode.InvalidDefinition,
                    $"법안 {selectedLaw.DisplayName} 정의가 올바르지 않습니다. H/D/L 소모가 필요합니다.");
            }

            if (!_state.Hdl.CanSpend(selectedLaw.WeeklyHdlCost))
            {
                return StoreActionFailure(
                    WeekControlActionCode.InsufficientResources,
                    $"법안 {selectedLaw.DisplayName} 집행에 필요한 H/D/L 자원이 부족합니다.");
            }

            try
            {
                _state.LawState.ActivateLaw(selectedLaw);
            }
            catch (InvalidOperationException)
            {
                return StoreActionFailure(
                    WeekControlActionCode.InvalidDefinition,
                    $"법안 {selectedLaw.DisplayName} 정의가 올바르지 않아 집행할 수 없습니다.");
            }

            string message = $"법안 {selectedLaw.DisplayName} 을(를) 집행했습니다.";
            LastActionResult = new WeekControlActionResult(true, WeekControlActionCode.Success, message);
            return LastActionResult;
        }

        private WeekAdvanceResult StoreAdvanceFailure(WeekControlActionCode code, string message)
        {
            LastActionResult = new WeekControlActionResult(false, code, message);
            return new WeekAdvanceResult(false, code, message, LastWeekOutcomeSummary);
        }

        private WeekControlActionResult StoreActionFailure(WeekControlActionCode code, string message)
        {
            LastActionResult = new WeekControlActionResult(false, code, message);
            return LastActionResult;
        }

        private WeekControlActionResult ClassifyEventChoiceFailure(InvalidOperationException exception)
        {
            string exceptionMessage = exception == null ? string.Empty : exception.Message ?? string.Empty;
            if (exceptionMessage.Contains("자원이 부족", StringComparison.Ordinal))
            {
                return StoreActionFailure(
                    WeekControlActionCode.InsufficientResources,
                    "이벤트 선택에 필요한 H/D/L 자원이 부족합니다.");
            }

            if (exceptionMessage.Contains("유효하지 않은 이벤트 선택지", StringComparison.Ordinal))
            {
                return StoreActionFailure(
                    WeekControlActionCode.InvalidChoice,
                    "유효하지 않은 이벤트 선택지입니다.");
            }

            return StoreActionFailure(
                WeekControlActionCode.InvalidDefinition,
                "이벤트 정의가 올바르지 않아 선택을 적용할 수 없습니다.");
        }

        private void SyncLastWeekOutcomeSummaryEventState()
        {
            if (LastWeekOutcomeSummary == null)
            {
                return;
            }

            List<string> formattedLines = new List<string>(LastWeekOutcomeSummary.FormattedLines ?? Array.Empty<string>());
            while (formattedLines.Count < 3)
            {
                formattedLines.Add(string.Empty);
            }

            string pendingEventCardId = _state.EventState.PendingCardId ?? string.Empty;
            formattedLines[2] = $"대기 이벤트: {FormatEmpty(pendingEventCardId)} | 완료 체인 수: {_state.EventState.CompletedChainIds.Count}";
            LastWeekOutcomeSummary = new WeekOutcomeSummary(
                LastWeekOutcomeSummary.WeekBefore,
                LastWeekOutcomeSummary.WeekAfter,
                LastWeekOutcomeSummary.HDelta,
                LastWeekOutcomeSummary.DDelta,
                LastWeekOutcomeSummary.LDelta,
                pendingEventCardId,
                _state.EventState.CompletedChainIds.Count,
                LastWeekOutcomeSummary.PhaseChangedProvinceIds,
                LastWeekOutcomeSummary.TopPressureIncreaseProvinceIds,
                formattedLines);
        }

        private Dictionary<string, ProvinceSnapshot> CaptureProvinceSnapshots(IReadOnlyList<ProvinceState> provinces)
        {
            Dictionary<string, ProvinceSnapshot> snapshots = new Dictionary<string, ProvinceSnapshot>(StringComparer.Ordinal);
            if (provinces == null)
            {
                return snapshots;
            }

            for (int i = 0; i < provinces.Count; i++)
            {
                ProvinceState province = provinces[i];
                if (province == null || string.IsNullOrWhiteSpace(province.ProvinceId))
                {
                    continue;
                }

                snapshots[province.ProvinceId] = new ProvinceSnapshot(
                    province.ProvinceId,
                    province.DisplayName,
                    province.Phase,
                    province.InfectionPressure);
            }

            return snapshots;
        }

        private WeekOutcomeSummary BuildWeekOutcomeSummary(
            IReadOnlyDictionary<string, ProvinceSnapshot> snapshots,
            int weekBefore,
            int hBefore,
            int dBefore,
            int lBefore,
            int completedChainCountBefore)
        {
            List<string> phaseChangedProvinceIds = new List<string>();
            List<KeyValuePair<string, int>> pressureDeltas = new List<KeyValuePair<string, int>>();

            for (int i = 0; i < _state.Provinces.Count; i++)
            {
                ProvinceState province = _state.Provinces[i];
                if (province == null || string.IsNullOrWhiteSpace(province.ProvinceId))
                {
                    continue;
                }

                if (!snapshots.TryGetValue(province.ProvinceId, out ProvinceSnapshot before))
                {
                    continue;
                }

                if (before.Phase != province.Phase)
                {
                    phaseChangedProvinceIds.Add(province.ProvinceId);
                }

                int pressureDelta = province.InfectionPressure - before.InfectionPressure;
                if (pressureDelta > 0)
                {
                    pressureDeltas.Add(new KeyValuePair<string, int>(province.ProvinceId, pressureDelta));
                }
            }

            pressureDeltas.Sort((left, right) =>
            {
                int deltaCompare = right.Value.CompareTo(left.Value);
                if (deltaCompare != 0)
                {
                    return deltaCompare;
                }

                return string.Compare(left.Key, right.Key, StringComparison.Ordinal);
            });

            List<string> topPressureIncreaseProvinceIds = new List<string>();
            int topCount = Math.Min(3, pressureDeltas.Count);
            for (int i = 0; i < topCount; i++)
            {
                topPressureIncreaseProvinceIds.Add(pressureDeltas[i].Key);
            }

            int completedChainCount = _state.EventState.CompletedChainIds.Count;
            string pendingEventCardId = _state.EventState.PendingCardId ?? string.Empty;
            List<string> formattedLines = new List<string>
            {
                $"주간 요약: {weekBefore}주 -> {_state.Week}주",
                $"H/D/L 변화: {FormatSignedDelta(_state.Hdl.H - hBefore)} / {FormatSignedDelta(_state.Hdl.D - dBefore)} / {FormatSignedDelta(_state.Hdl.L - lBefore)}",
                $"대기 이벤트: {FormatEmpty(pendingEventCardId)} | 완료 체인 수: {completedChainCount}",
                $"질병 단계 변화: {FormatProvinceList(phaseChangedProvinceIds)}",
                $"감염 압력 증가 상위: {FormatProvinceList(topPressureIncreaseProvinceIds)}"
            };

            if (completedChainCountBefore != completedChainCount && string.IsNullOrWhiteSpace(pendingEventCardId))
            {
                formattedLines[2] = $"대기 이벤트: 없음 | 완료 체인 수: {completedChainCount}";
            }

            return new WeekOutcomeSummary(
                weekBefore,
                _state.Week,
                _state.Hdl.H - hBefore,
                _state.Hdl.D - dBefore,
                _state.Hdl.L - lBefore,
                pendingEventCardId,
                completedChainCount,
                phaseChangedProvinceIds,
                topPressureIncreaseProvinceIds,
                formattedLines);
        }

        private LawDefinitionSO FindLawById(string lawId)
        {
            for (int i = 0; i < _availableLaws.Count; i++)
            {
                LawDefinitionSO law = _availableLaws[i];
                if (law == null)
                {
                    continue;
                }

                if (string.Equals(law.LawId, lawId, StringComparison.Ordinal))
                {
                    return law;
                }
            }

            return null;
        }

        private bool IsLawAlreadyActive(string lawId)
        {
            for (int i = 0; i < _state.LawState.ActiveLaws.Count; i++)
            {
                LawDefinitionSO activeLaw = _state.LawState.ActiveLaws[i];
                if (activeLaw == null)
                {
                    continue;
                }

                if (string.Equals(activeLaw.LawId, lawId, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private void SyncAvailableLaws(IReadOnlyList<LawDefinitionSO> availableLaws)
        {
            _availableLaws.Clear();
            if (availableLaws == null)
            {
                return;
            }

            for (int i = 0; i < availableLaws.Count; i++)
            {
                LawDefinitionSO law = availableLaws[i];
                if (law == null || string.IsNullOrWhiteSpace(law.LawId))
                {
                    continue;
                }

                _availableLaws.Add(law);
            }

            _availableLaws.Sort((left, right) =>
                string.Compare(left.LawId, right.LawId, StringComparison.Ordinal));
        }

        private string FormatProvinceList(IReadOnlyList<string> provinceIds)
        {
            if (provinceIds == null || provinceIds.Count == 0)
            {
                return "없음";
            }

            List<string> labels = new List<string>(provinceIds.Count);
            for (int i = 0; i < provinceIds.Count; i++)
            {
                labels.Add(ResolveProvinceLabel(provinceIds[i]));
            }

            return string.Join(", ", labels);
        }

        private string ResolveProvinceLabel(string provinceId)
        {
            if (string.IsNullOrWhiteSpace(provinceId))
            {
                return "알 수 없음";
            }

            for (int i = 0; i < _state.Provinces.Count; i++)
            {
                ProvinceState province = _state.Provinces[i];
                if (province == null)
                {
                    continue;
                }

                if (!string.Equals(province.ProvinceId, provinceId, StringComparison.Ordinal))
                {
                    continue;
                }

                return string.IsNullOrWhiteSpace(province.DisplayName)
                    ? province.ProvinceId
                    : $"{province.DisplayName} ({province.ProvinceId})";
            }

            return provinceId;
        }

        private static string FormatSignedDelta(int value)
        {
            return value > 0 ? $"+{value}" : value.ToString();
        }

        private static string FormatEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "없음" : value;
        }
    }
}
