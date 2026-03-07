using System;
using System.Collections.Generic;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PoxAndCrown.Runtime.UI
{
    public class RuntimeHudPresenter : MonoBehaviour
    {
        private sealed class ChoiceButtonEntry
        {
            public ChoiceButtonEntry(Button button, Text label)
            {
                Button = button;
                Label = label;
            }

            public Button Button { get; }

            public Text Label { get; }
        }

        private static readonly Color DefaultTabColor = new Color(0.42f, 0.31f, 0.20f, 0.96f);
        private static readonly Color ActiveTabColor = new Color(0.57f, 0.16f, 0.15f, 0.98f);
        private static readonly Color DisabledTabColor = new Color(0.29f, 0.24f, 0.20f, 0.68f);

        [SerializeField] private bool _autoBuildUi = false;
        [SerializeField] private Text _weekText;
        [SerializeField] private Text _hdlText;
        [SerializeField] private Text _eventText;
        [SerializeField] private Text _actionFeedbackText;
        [SerializeField] private Text _lawSelectionText;
        [SerializeField] private Text _activeLawsText;
        [SerializeField] private Text _weekOutcomeText;
        [SerializeField] private Text _tooltipText;
        [SerializeField] private Button _nextWeekButton;
        [SerializeField] private Button _riskModeButton;
        [SerializeField] private Button _capacityModeButton;
        [SerializeField] private Button _estimatedCasesModeButton;
        [SerializeField] private Button _transmissionRouteModeButton;
        [SerializeField] private Button _complianceOrderModeButton;
        [SerializeField] private Button _economicImpactModeButton;
        [SerializeField] private Button _prevLawButton;
        [SerializeField] private Button _nextLawButton;
        [SerializeField] private Button _activateLawButton;
        [SerializeField] private RectTransform _choiceContainer;
        [SerializeField] private Button _choiceButtonTemplate;

        private readonly List<ChoiceButtonEntry> _choiceButtons = new List<ChoiceButtonEntry>();

        private WeekControlPanel _weekControlPanel;
        private MapModeController _mapModeController;
        private RuntimeProvinceMapView _mapView;
        private ProvinceTooltipPresenter _tooltipPresenter;
        private Font _font;
        private bool _uiReady;
        private int _selectedLawIndex;

        public string CurrentTooltipText => _tooltipText == null ? string.Empty : _tooltipText.text;

        public string CurrentLawSelectionText => _lawSelectionText == null ? string.Empty : _lawSelectionText.text;

        public string CurrentActiveLawsText => _activeLawsText == null ? string.Empty : _activeLawsText.text;

        public string CurrentActionFeedbackText => _actionFeedbackText == null ? string.Empty : _actionFeedbackText.text;

        public string CurrentWeekOutcomeText => _weekOutcomeText == null ? string.Empty : _weekOutcomeText.text;

        public string CurrentEventStatusText => _eventText == null ? string.Empty : _eventText.text;

        public string CurrentTooltipProvinceId { get; private set; } = string.Empty;

        public void Initialize(
            WeekControlPanel weekControlPanel,
            MapModeController mapModeController,
            RuntimeProvinceMapView mapView,
            ProvinceTooltipPresenter tooltipPresenter)
        {
            _weekControlPanel = weekControlPanel;
            _mapModeController = mapModeController;
            _mapView = mapView;
            _tooltipPresenter = tooltipPresenter;

            EnsureUiBuilt();
            RefreshView();
        }

        private void Update()
        {
            if (!_uiReady || _weekControlPanel == null || !_weekControlPanel.IsInitialized)
            {
                return;
            }

            RefreshView();
        }

        private void EnsureUiBuilt()
        {
            if (_uiReady)
            {
                return;
            }

            EnsureEventSystem();

            if (_autoBuildUi)
            {
                BuildFallbackUi();
            }

            ValidateReferences();
            WireButtons();

            if (_choiceButtonTemplate != null)
            {
                _choiceButtonTemplate.gameObject.SetActive(false);
            }

            _uiReady = true;
        }

        private void EnsureEventSystem()
        {
            EventSystem existingEventSystem = FindFirstObjectByType<EventSystem>();
            if (existingEventSystem != null)
            {
                return;
            }

            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.transform.SetParent(transform, false);
            eventSystemObject.AddComponent<EventSystem>();

            Type inputSystemModuleType = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputSystemModuleType != null)
            {
                eventSystemObject.AddComponent(inputSystemModuleType);
                return;
            }

            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        private void ValidateReferences()
        {
            List<string> missing = new List<string>();
            AddIfMissing(missing, _weekText, "WeekText");
            AddIfMissing(missing, _hdlText, "HdlText");
            AddIfMissing(missing, _eventText, "EventText");
            AddIfMissing(missing, _actionFeedbackText, "ActionFeedbackText");
            AddIfMissing(missing, _lawSelectionText, "LawSelectionText");
            AddIfMissing(missing, _activeLawsText, "ActiveLawsText");
            AddIfMissing(missing, _weekOutcomeText, "WeekOutcomeText");
            AddIfMissing(missing, _tooltipText, "TooltipText");
            AddIfMissing(missing, _nextWeekButton, "NextWeekButton");
            AddIfMissing(missing, _riskModeButton, "RiskModeButton");
            AddIfMissing(missing, _capacityModeButton, "CapacityModeButton");
            AddIfMissing(missing, _estimatedCasesModeButton, "EstimatedCasesModeButton");
            AddIfMissing(missing, _transmissionRouteModeButton, "TransmissionRouteModeButton");
            AddIfMissing(missing, _complianceOrderModeButton, "ComplianceOrderModeButton");
            AddIfMissing(missing, _economicImpactModeButton, "EconomicImpactModeButton");
            AddIfMissing(missing, _prevLawButton, "PrevLawButton");
            AddIfMissing(missing, _nextLawButton, "NextLawButton");
            AddIfMissing(missing, _activateLawButton, "ActivateLawButton");
            AddIfMissing(missing, _choiceContainer, "ChoiceContainer");
            AddIfMissing(missing, _choiceButtonTemplate, "ChoiceButtonTemplate");

            if (_choiceButtonTemplate != null)
            {
                Text label = _choiceButtonTemplate.GetComponentInChildren<Text>(true);
                if (label == null)
                {
                    missing.Add("ChoiceButtonTemplate.Label");
                }
            }

            if (missing.Count > 0)
            {
                throw new InvalidOperationException($"HUD 참조가 누락되었습니다: {string.Join(", ", missing)}");
            }
        }

        private static void AddIfMissing<T>(ICollection<string> missing, T target, string label) where T : UnityEngine.Object
        {
            if (target == null)
            {
                missing.Add(label);
            }
        }

        private void WireButtons()
        {
            BindButton(_nextWeekButton, OnNextWeekClicked);
            BindButton(_riskModeButton, OnRiskModeClicked);
            BindButton(_capacityModeButton, OnCapacityModeClicked);
            BindButton(_estimatedCasesModeButton, OnEstimatedCasesModeClicked);
            BindButton(_transmissionRouteModeButton, OnTransmissionRouteModeClicked);
            BindButton(_complianceOrderModeButton, OnComplianceOrderModeClicked);
            BindButton(_economicImpactModeButton, OnEconomicImpactModeClicked);
            BindButton(_prevLawButton, OnPrevLawClicked);
            BindButton(_nextLawButton, OnNextLawClicked);
            BindButton(_activateLawButton, OnActivateLawClicked);
        }

        private static void BindButton(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button == null)
            {
                return;
            }

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(action);
        }

        private void RefreshView()
        {
            GameState state = _weekControlPanel == null ? null : _weekControlPanel.CurrentState;
            if (state == null)
            {
                return;
            }

            _weekText.text = $"주차: {state.Week}";
            _hdlText.text = $"자원 H/D/L: {state.Hdl.H} / {state.Hdl.D} / {state.Hdl.L}";
            _eventText.text = state.EventState.IsAwaitingChoice
                ? $"이벤트 상태: 선택 필요 - {state.EventState.PendingCardId}"
                : "이벤트 상태: 대기 없음";
            _nextWeekButton.interactable = !state.EventState.IsAwaitingChoice;

            RefreshModeButtons();
            RefreshFeedbackTexts();
            RefreshLawSection(state);
            RefreshChoiceButtons(state.EventState.PendingChoices);

            MapMode currentMode = _mapModeController == null ? MapMode.Risk : _mapModeController.CurrentMode;
            _mapView?.Refresh(currentMode, state.Provinces);

            ProvinceState targetProvince = ResolveTooltipTargetProvince(state);
            if (targetProvince == null || _tooltipPresenter == null)
            {
                _tooltipText.text = "툴팁: 표시할 지역이 없습니다.";
                CurrentTooltipProvinceId = string.Empty;
                return;
            }

            CurrentTooltipProvinceId = targetProvince.ProvinceId;
            _tooltipText.text = $"툴팁 대상: {targetProvince.DisplayName} ({targetProvince.ProvinceId})\n{_tooltipPresenter.BuildTooltip(targetProvince, 3)}";
        }

        private void RefreshModeButtons()
        {
            MapMode currentMode = _mapModeController == null ? MapMode.Risk : _mapModeController.CurrentMode;
            SetButtonVisual(_riskModeButton, currentMode == MapMode.Risk);
            SetButtonVisual(_capacityModeButton, currentMode == MapMode.Capacity);
            SetButtonVisual(_estimatedCasesModeButton, currentMode == MapMode.EstimatedCases);
            SetButtonVisual(_transmissionRouteModeButton, currentMode == MapMode.TransmissionRoute);
            SetButtonVisual(_complianceOrderModeButton, currentMode == MapMode.ComplianceOrder);
            SetButtonVisual(_economicImpactModeButton, currentMode == MapMode.EconomicImpact);
        }

        private static void SetButtonVisual(Button button, bool isSelected)
        {
            if (button == null)
            {
                return;
            }

            Image image = button.GetComponent<Image>();
            if (image == null)
            {
                return;
            }

            image.color = !button.interactable
                ? DisabledTabColor
                : isSelected
                    ? ActiveTabColor
                    : DefaultTabColor;
        }

        private void RefreshFeedbackTexts()
        {
            string actionMessage = _weekControlPanel == null ? string.Empty : _weekControlPanel.LastActionResult.Message;
            _actionFeedbackText.text = string.IsNullOrWhiteSpace(actionMessage)
                ? "최근 행동 결과: 아직 없습니다."
                : $"최근 행동 결과: {actionMessage}";

            WeekOutcomeSummary summary = _weekControlPanel == null ? null : _weekControlPanel.LastWeekOutcomeSummary;
            _weekOutcomeText.text = summary == null || summary.FormattedLines == null || summary.FormattedLines.Count == 0
                ? "주간 요약: 아직 없습니다."
                : string.Join("\n", summary.FormattedLines);
        }

        private void RefreshLawSection(GameState state)
        {
            IReadOnlyList<LawDefinitionSO> laws = _weekControlPanel == null ? null : _weekControlPanel.AvailableLaws;
            if (laws == null || laws.Count == 0)
            {
                _selectedLawIndex = 0;
                _lawSelectionText.text = "법안 선택: 사용 가능한 법안이 없습니다.";
                _activeLawsText.text = "활성 법안: 없음";
                _prevLawButton.interactable = false;
                _nextLawButton.interactable = false;
                _activateLawButton.interactable = false;
                return;
            }

            if (_selectedLawIndex < 0 || _selectedLawIndex >= laws.Count)
            {
                _selectedLawIndex = 0;
            }

            LawDefinitionSO selectedLaw = laws[_selectedLawIndex];
            if (selectedLaw == null)
            {
                _lawSelectionText.text = "법안 선택: 데이터가 비어 있습니다.";
                _activeLawsText.text = BuildActiveLawsText(state);
                _activateLawButton.interactable = false;
                return;
            }

            bool isActive = IsLawActive(state, selectedLaw.LawId);
            bool canSpend = state.Hdl.CanSpend(selectedLaw.WeeklyHdlCost);
            _prevLawButton.interactable = laws.Count > 1;
            _nextLawButton.interactable = laws.Count > 1;
            _activateLawButton.interactable = !isActive && canSpend;
            SetButtonVisual(_activateLawButton, false);

            string statusText = isActive ? "활성" : (canSpend ? "집행 가능" : "자원 부족");
            _lawSelectionText.text =
                $"법안 선택 [{_selectedLawIndex + 1}/{laws.Count}]\n" +
                $"{selectedLaw.DisplayName} ({selectedLaw.LawId})\n" +
                $"주간 소모 H/D/L: {selectedLaw.WeeklyHdlCost.H}/{selectedLaw.WeeklyHdlCost.D}/{selectedLaw.WeeklyHdlCost.L}\n" +
                $"효과 유입/확산/순응: {selectedLaw.IngressModifier}/{selectedLaw.SpreadModifier}/{selectedLaw.ComplianceModifier} | 상태: {statusText}";
            _activeLawsText.text = BuildActiveLawsText(state);
        }

        private void RefreshChoiceButtons(IReadOnlyList<EventChoiceDefinition> pendingChoices)
        {
            int choiceCount = pendingChoices?.Count ?? 0;
            EnsureChoiceButtonPool(choiceCount);

            for (int i = 0; i < _choiceButtons.Count; i++)
            {
                ChoiceButtonEntry entry = _choiceButtons[i];
                bool isVisible = i < choiceCount;
                entry.Button.gameObject.SetActive(isVisible);
                if (!isVisible)
                {
                    continue;
                }

                EventChoiceDefinition choice = pendingChoices[i];
                entry.Label.text = BuildChoiceLabel(choice);
                entry.Button.onClick.RemoveAllListeners();
                string capturedChoiceId = choice.ChoiceId;
                entry.Button.onClick.AddListener(() => OnChoiceClicked(capturedChoiceId));
                SetButtonVisual(entry.Button, false);
            }
        }

        private void EnsureChoiceButtonPool(int requiredCount)
        {
            while (_choiceButtons.Count < requiredCount)
            {
                Button button = _choiceButtons.Count == 0
                    ? _choiceButtonTemplate
                    : Instantiate(_choiceButtonTemplate, _choiceContainer);
                button.gameObject.name = $"ChoiceButton_{_choiceButtons.Count + 1}";
                button.gameObject.SetActive(false);
                Text label = button.GetComponentInChildren<Text>(true);
                _choiceButtons.Add(new ChoiceButtonEntry(button, label));
            }
        }

        private static string BuildChoiceLabel(EventChoiceDefinition choice)
        {
            if (choice == null)
            {
                return string.Empty;
            }

            string label = $"{choice.ChoiceId} · {choice.Label}";
            if (choice.Effects == null || choice.Effects.Count == 0)
            {
                return label;
            }

            EventEffectDefinition effect = choice.Effects[0];
            string effectText = effect.EffectType == EventEffectType.AdjustCompliance
                ? $"순응도 {FormatSignedValue(effect.Value)}"
                : $"감염압 {FormatSignedValue(effect.Value)}";
            return $"{label}\n{effectText} | 비용 H/D/L: {effect.Cost.H}/{effect.Cost.D}/{effect.Cost.L}";
        }

        private static string FormatSignedValue(int value)
        {
            return value > 0 ? $"+{value}" : value.ToString();
        }

        private void OnNextWeekClicked()
        {
            if (_weekControlPanel == null)
            {
                return;
            }

            _weekControlPanel.TryNextWeekDetailed();
            RefreshView();
        }

        private void OnRiskModeClicked()
        {
            _mapModeController?.SetRiskMode();
            RefreshView();
        }

        private void OnCapacityModeClicked()
        {
            _mapModeController?.SetCapacityMode();
            RefreshView();
        }

        private void OnEstimatedCasesModeClicked()
        {
            _mapModeController?.SetEstimatedCasesMode();
            RefreshView();
        }

        private void OnTransmissionRouteModeClicked()
        {
            _mapModeController?.SetTransmissionRouteMode();
            RefreshView();
        }

        private void OnComplianceOrderModeClicked()
        {
            _mapModeController?.SetComplianceOrderMode();
            RefreshView();
        }

        private void OnEconomicImpactModeClicked()
        {
            _mapModeController?.SetEconomicImpactMode();
            RefreshView();
        }

        private void OnChoiceClicked(string choiceId)
        {
            if (_weekControlPanel == null || string.IsNullOrWhiteSpace(choiceId))
            {
                return;
            }

            _weekControlPanel.TrySelectEventChoiceDetailed(choiceId);
            RefreshView();
        }

        private void OnPrevLawClicked()
        {
            IReadOnlyList<LawDefinitionSO> laws = _weekControlPanel == null ? null : _weekControlPanel.AvailableLaws;
            if (laws == null || laws.Count == 0)
            {
                return;
            }

            _selectedLawIndex = (_selectedLawIndex - 1 + laws.Count) % laws.Count;
            RefreshView();
        }

        private void OnNextLawClicked()
        {
            IReadOnlyList<LawDefinitionSO> laws = _weekControlPanel == null ? null : _weekControlPanel.AvailableLaws;
            if (laws == null || laws.Count == 0)
            {
                return;
            }

            _selectedLawIndex = (_selectedLawIndex + 1) % laws.Count;
            RefreshView();
        }

        private void OnActivateLawClicked()
        {
            if (_weekControlPanel == null)
            {
                return;
            }

            IReadOnlyList<LawDefinitionSO> laws = _weekControlPanel.AvailableLaws;
            if (laws == null || laws.Count == 0)
            {
                return;
            }

            if (_selectedLawIndex < 0 || _selectedLawIndex >= laws.Count)
            {
                _selectedLawIndex = 0;
            }

            LawDefinitionSO law = laws[_selectedLawIndex];
            if (law == null)
            {
                return;
            }

            _weekControlPanel.TryActivateLawDetailed(law.LawId);
            RefreshView();
        }

        private void BuildFallbackUi()
        {
            if (_weekText != null)
            {
                return;
            }

            GameObject canvasObject = new GameObject("RuntimeHudCanvas");
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();

            GameObject panel = CreateUiObject("FallbackPanel", canvasObject.transform);
            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = new Color(0f, 0f, 0f, 0.58f);

            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0f, 1f);
            panelRect.anchorMax = new Vector2(0f, 1f);
            panelRect.pivot = new Vector2(0f, 1f);
            panelRect.anchoredPosition = new Vector2(12f, -12f);
            panelRect.sizeDelta = new Vector2(430f, 1040f);

            _weekText = CreateText("WeekText", panel.transform, new Vector2(10f, -10f), new Vector2(400f, 26f), 18);
            _hdlText = CreateText("HdlText", panel.transform, new Vector2(10f, -40f), new Vector2(400f, 26f), 16);
            _eventText = CreateText("EventText", panel.transform, new Vector2(10f, -70f), new Vector2(410f, 52f), 15);
            _actionFeedbackText = CreateText("ActionFeedbackText", panel.transform, new Vector2(10f, -128f), new Vector2(410f, 48f), 14);

            _nextWeekButton = CreateButton("다음 주 진행", panel.transform, new Vector2(10f, -182f), new Vector2(130f, 34f), null).Button;
            _riskModeButton = CreateButton("위험도", panel.transform, new Vector2(150f, -182f), new Vector2(130f, 34f), null).Button;
            _capacityModeButton = CreateButton("수용력", panel.transform, new Vector2(290f, -182f), new Vector2(130f, 34f), null).Button;
            _estimatedCasesModeButton = CreateButton("추정감염", panel.transform, new Vector2(10f, -222f), new Vector2(130f, 34f), null).Button;
            _transmissionRouteModeButton = CreateButton("전염경로", panel.transform, new Vector2(150f, -222f), new Vector2(130f, 34f), null).Button;
            _complianceOrderModeButton = CreateButton("순응/치안", panel.transform, new Vector2(290f, -222f), new Vector2(130f, 34f), null).Button;
            _economicImpactModeButton = CreateButton("경제타격", panel.transform, new Vector2(10f, -262f), new Vector2(130f, 34f), null).Button;

            _lawSelectionText = CreateText("LawSelectionText", panel.transform, new Vector2(10f, -306f), new Vector2(410f, 78f), 14);
            _prevLawButton = CreateButton("법안 이전", panel.transform, new Vector2(10f, -390f), new Vector2(130f, 32f), null).Button;
            _nextLawButton = CreateButton("법안 다음", panel.transform, new Vector2(150f, -390f), new Vector2(130f, 32f), null).Button;
            _activateLawButton = CreateButton("법안 집행", panel.transform, new Vector2(290f, -390f), new Vector2(130f, 32f), null).Button;
            _activeLawsText = CreateText("ActiveLawsText", panel.transform, new Vector2(10f, -430f), new Vector2(410f, 96f), 14);

            Text choiceTitle = CreateText("ChoiceTitle", panel.transform, new Vector2(10f, -534f), new Vector2(390f, 24f), 15);
            choiceTitle.text = "이벤트 선택지";

            GameObject choiceContainerObject = CreateUiObject("ChoiceContainer", panel.transform);
            _choiceContainer = choiceContainerObject.GetComponent<RectTransform>();
            _choiceContainer.anchorMin = new Vector2(0f, 1f);
            _choiceContainer.anchorMax = new Vector2(0f, 1f);
            _choiceContainer.pivot = new Vector2(0f, 1f);
            _choiceContainer.anchoredPosition = new Vector2(10f, -564f);
            _choiceContainer.sizeDelta = new Vector2(410f, 170f);

            _choiceButtonTemplate = CreateButton("선택지 템플릿", _choiceContainer, new Vector2(0f, 0f), new Vector2(400f, 72f), null).Button;
            Text templateLabel = _choiceButtonTemplate.GetComponentInChildren<Text>();
            if (templateLabel != null)
            {
                templateLabel.alignment = TextAnchor.UpperLeft;
                templateLabel.resizeTextForBestFit = false;
            }

            _weekOutcomeText = CreateText("WeekOutcomeText", panel.transform, new Vector2(10f, -746f), new Vector2(410f, 108f), 14);
            _tooltipText = CreateText("TooltipText", panel.transform, new Vector2(10f, -862f), new Vector2(410f, 170f), 14);
            _tooltipText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _tooltipText.verticalOverflow = VerticalWrapMode.Truncate;
        }

        private ChoiceButtonEntry CreateButton(
            string label,
            Transform parent,
            Vector2 anchoredPosition,
            Vector2 sizeDelta,
            UnityEngine.Events.UnityAction onClick)
        {
            GameObject buttonObject = CreateUiObject($"Button_{label}", parent);
            Image image = buttonObject.AddComponent<Image>();
            image.color = DefaultTabColor;

            Button button = buttonObject.AddComponent<Button>();
            if (onClick != null)
            {
                button.onClick.AddListener(onClick);
            }

            RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0f, 1f);
            buttonRect.anchorMax = new Vector2(0f, 1f);
            buttonRect.pivot = new Vector2(0f, 1f);
            buttonRect.anchoredPosition = anchoredPosition;
            buttonRect.sizeDelta = sizeDelta;

            Text buttonText = CreateText("Label", buttonObject.transform, new Vector2(0f, 0f), sizeDelta, 14);
            buttonText.alignment = TextAnchor.MiddleCenter;
            buttonText.text = label;

            return new ChoiceButtonEntry(button, buttonText);
        }

        private Text CreateText(string name, Transform parent, Vector2 anchoredPosition, Vector2 sizeDelta, int fontSize)
        {
            GameObject textObject = CreateUiObject(name, parent);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;

            Text text = textObject.AddComponent<Text>();
            text.font = ResolveFont();
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.text = string.Empty;
            return text;
        }

        private Font ResolveFont()
        {
            if (_font != null)
            {
                return _font;
            }

            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null)
            {
                _font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            return _font;
        }

        private static GameObject CreateUiObject(string name, Transform parent)
        {
            GameObject gameObject = new GameObject(name);
            gameObject.transform.SetParent(parent, false);
            gameObject.AddComponent<RectTransform>();
            return gameObject;
        }

        public void RefreshForTests()
        {
            RefreshView();
        }

        private static bool IsLawActive(GameState state, string lawId)
        {
            if (state == null || string.IsNullOrWhiteSpace(lawId))
            {
                return false;
            }

            for (int i = 0; i < state.LawState.ActiveLaws.Count; i++)
            {
                LawDefinitionSO activeLaw = state.LawState.ActiveLaws[i];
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

        private static string BuildActiveLawsText(GameState state)
        {
            if (state == null || state.LawState.ActiveLaws.Count == 0)
            {
                return "활성 법안: 없음";
            }

            List<string> lines = new List<string>();
            lines.Add("활성 법안:");
            for (int i = 0; i < state.LawState.ActiveLaws.Count; i++)
            {
                LawDefinitionSO law = state.LawState.ActiveLaws[i];
                if (law == null)
                {
                    continue;
                }

                lines.Add($"- {law.DisplayName} ({law.LawId})");
            }

            return string.Join("\n", lines);
        }

        private ProvinceState ResolveTooltipTargetProvince(GameState state)
        {
            if (_mapView == null || state == null || state.Provinces == null || state.Provinces.Count == 0)
            {
                return null;
            }

            for (int i = 0; i < state.Provinces.Count; i++)
            {
                ProvinceState province = state.Provinces[i];
                if (province == null)
                {
                    continue;
                }

                if (string.Equals(province.ProvinceId, _mapView.SelectedProvinceId, StringComparison.Ordinal))
                {
                    return province;
                }
            }

            for (int i = 0; i < state.Provinces.Count; i++)
            {
                ProvinceState province = state.Provinces[i];
                if (province == null || string.IsNullOrWhiteSpace(province.ProvinceId))
                {
                    continue;
                }

                _mapView.TrySelectProvince(province.ProvinceId);
                return province;
            }

            return null;
        }
    }
}
