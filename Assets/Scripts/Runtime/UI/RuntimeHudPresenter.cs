using System;
using System.Collections.Generic;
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

        [SerializeField] private bool _autoBuildUi = true;

        private readonly List<ChoiceButtonEntry> _choiceButtons = new List<ChoiceButtonEntry>();

        private WeekControlPanel _weekControlPanel;
        private MapModeController _mapModeController;
        private RuntimeProvinceMapView _mapView;
        private ProvinceTooltipPresenter _tooltipPresenter;

        private Text _weekText;
        private Text _hdlText;
        private Text _eventText;
        private Text _tooltipText;
        private Button _nextWeekButton;
        private RectTransform _choiceContainer;
        private Font _font;
        private bool _uiReady;

        public string CurrentTooltipText => _tooltipText == null ? string.Empty : _tooltipText.text;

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
            if (_uiReady || !_autoBuildUi)
            {
                return;
            }

            EnsureEventSystem();

            GameObject canvasObject = new GameObject("RuntimeHudCanvas");
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();

            GameObject panel = CreateUiObject("Panel", canvasObject.transform);
            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = new Color(0f, 0f, 0f, 0.58f);

            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0f, 1f);
            panelRect.anchorMax = new Vector2(0f, 1f);
            panelRect.pivot = new Vector2(0f, 1f);
            panelRect.anchoredPosition = new Vector2(12f, -12f);
            panelRect.sizeDelta = new Vector2(430f, 640f);

            _weekText = CreateText("WeekText", panel.transform, new Vector2(10f, -10f), new Vector2(400f, 26f), 18);
            _hdlText = CreateText("HdlText", panel.transform, new Vector2(10f, -40f), new Vector2(400f, 26f), 16);
            _eventText = CreateText("EventText", panel.transform, new Vector2(10f, -70f), new Vector2(400f, 50f), 15);

            _nextWeekButton = CreateButton("다음 주 진행", panel.transform, new Vector2(10f, -125f), new Vector2(130f, 34f), OnNextWeekClicked).Button;
            CreateButton("위험도", panel.transform, new Vector2(150f, -125f), new Vector2(130f, 34f), OnRiskModeClicked);
            CreateButton("수용력", panel.transform, new Vector2(290f, -125f), new Vector2(130f, 34f), OnCapacityModeClicked);
            CreateButton("추정감염", panel.transform, new Vector2(10f, -165f), new Vector2(130f, 34f), OnEstimatedCasesModeClicked);
            CreateButton("전염경로", panel.transform, new Vector2(150f, -165f), new Vector2(130f, 34f), OnTransmissionRouteModeClicked);
            CreateButton("순응/치안", panel.transform, new Vector2(290f, -165f), new Vector2(130f, 34f), OnComplianceOrderModeClicked);
            CreateButton("경제타격", panel.transform, new Vector2(10f, -205f), new Vector2(130f, 34f), OnEconomicImpactModeClicked);

            Text choiceTitle = CreateText("ChoiceTitle", panel.transform, new Vector2(10f, -250f), new Vector2(390f, 24f), 15);
            choiceTitle.text = "이벤트 선택지";

            GameObject choiceContainerObject = CreateUiObject("ChoiceContainer", panel.transform);
            _choiceContainer = choiceContainerObject.GetComponent<RectTransform>();
            _choiceContainer.anchorMin = new Vector2(0f, 1f);
            _choiceContainer.anchorMax = new Vector2(0f, 1f);
            _choiceContainer.pivot = new Vector2(0f, 1f);
            _choiceContainer.anchoredPosition = new Vector2(10f, -280f);
            _choiceContainer.sizeDelta = new Vector2(410f, 170f);

            _tooltipText = CreateText("TooltipText", panel.transform, new Vector2(10f, -465f), new Vector2(410f, 165f), 14);
            _tooltipText.alignment = TextAnchor.UpperLeft;
            _tooltipText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _tooltipText.verticalOverflow = VerticalWrapMode.Truncate;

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

            Type inputSystemModuleType =
                Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputSystemModuleType != null)
            {
                eventSystemObject.AddComponent(inputSystemModuleType);
                return;
            }

            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        private void RefreshView()
        {
            GameState state = _weekControlPanel.CurrentState;
            if (state == null)
            {
                return;
            }

            _weekText.text = $"주차: {state.Week}";
            _hdlText.text = $"자원 H/D/L: {state.Hdl.H} / {state.Hdl.D} / {state.Hdl.L}";
            _eventText.text = state.EventState.IsAwaitingChoice
                ? $"이벤트 대기: {state.EventState.PendingCardId}"
                : "이벤트 대기: 없음";
            _nextWeekButton.interactable = !state.EventState.IsAwaitingChoice;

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
            _tooltipText.text =
                $"툴팁 대상: {targetProvince.DisplayName} ({targetProvince.ProvinceId})\n{_tooltipPresenter.BuildTooltip(targetProvince, 3)}";
        }

        private void RefreshChoiceButtons(IReadOnlyList<EventChoiceDefinition> pendingChoices)
        {
            int choiceCount = pendingChoices?.Count ?? 0;
            while (_choiceButtons.Count < choiceCount)
            {
                int nextIndex = _choiceButtons.Count;
                ChoiceButtonEntry entry = CreateButton(
                    $"선택 {nextIndex + 1}",
                    _choiceContainer,
                    new Vector2(0f, -(nextIndex * 36f)),
                    new Vector2(400f, 32f),
                    null);
                _choiceButtons.Add(entry);
            }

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
                entry.Label.text = $"{choice.ChoiceId}: {choice.Label}";
                entry.Button.onClick.RemoveAllListeners();
                string capturedChoiceId = choice.ChoiceId;
                entry.Button.onClick.AddListener(() => OnChoiceClicked(capturedChoiceId));
            }
        }

        private void OnNextWeekClicked()
        {
            if (_weekControlPanel == null)
            {
                return;
            }

            _weekControlPanel.NextWeek();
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

            _weekControlPanel.SelectEventChoice(choiceId);
            RefreshView();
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
            image.color = new Color(0.16f, 0.16f, 0.16f, 0.95f);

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

        private Text CreateText(
            string name,
            Transform parent,
            Vector2 anchoredPosition,
            Vector2 sizeDelta,
            int fontSize)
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
