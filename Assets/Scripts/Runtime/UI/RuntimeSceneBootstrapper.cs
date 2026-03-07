using System;
using System.Collections.Generic;
using System.Linq;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.Simulation;
using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace PoxAndCrown.Runtime.UI
{
    public class RuntimeSceneBootstrapper : MonoBehaviour
    {
        private const string RuntimeHudPrefabPath = "UI/RuntimeHudRoot";

        [Header("데이터 참조")]
        [SerializeField] private ProvinceDefinitionSO[] _provinceDefinitions = Array.Empty<ProvinceDefinitionSO>();
        [SerializeField] private LawDefinitionSO[] _lawDefinitions = Array.Empty<LawDefinitionSO>();
        [SerializeField] private EventCardDefinitionSO[] _eventCards = Array.Empty<EventCardDefinitionSO>();

        [Header("초기 자원")]
        [SerializeField] private int _initialH = 20;
        [SerializeField] private int _initialD = 20;
        [SerializeField] private int _initialL = 20;

        [Header("컴포넌트")]
        [SerializeField] private WeekControlPanel _weekControlPanel;
        [SerializeField] private MapModeController _mapModeController;
        [SerializeField] private RuntimeProvinceMapView _mapView;
        [SerializeField] private ProvinceTooltipPresenter _tooltipPresenter;
        [SerializeField] private RuntimeHudPresenter _hudPresenter;
        [SerializeField] private bool _allowHudRuntimeFallback;

        [SerializeField] private bool _autoInitializeOnAwake = true;

        private static bool _sceneHookRegistered;
        private bool _isInitialized;

        public WeekControlPanel WeekControlPanel => _weekControlPanel;

        public MapModeController MapModeController => _mapModeController;

        public RuntimeProvinceMapView MapView => _mapView;

        public RuntimeHudPresenter HudPresenter => _hudPresenter;

        public IReadOnlyList<EventCardDefinitionSO> EventCards => _eventCards;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterSampleSceneHook()
        {
            if (_sceneHookRegistered)
            {
                return;
            }

            SceneManager.sceneLoaded += OnSceneLoaded;
            _sceneHookRegistered = true;
        }

        private static void OnSceneLoaded(Scene loadedScene, LoadSceneMode mode)
        {
            if (!loadedScene.IsValid() || !string.Equals(loadedScene.name, "SampleScene", StringComparison.Ordinal))
            {
                return;
            }

            RuntimeSceneBootstrapper existing = FindFirstObjectByType<RuntimeSceneBootstrapper>();
            if (existing != null)
            {
                return;
            }

            GameObject runtimeRoot = new GameObject("RuntimeRoot");
            runtimeRoot.AddComponent<RuntimeSceneBootstrapper>();
        }

        private void Awake()
        {
            if (_autoInitializeOnAwake)
            {
                InitializeRuntime();
            }
        }

        public void SetDataForTests(
            ProvinceDefinitionSO[] provinceDefinitions,
            LawDefinitionSO[] lawDefinitions,
            EventCardDefinitionSO[] eventCards)
        {
            _provinceDefinitions = provinceDefinitions ?? Array.Empty<ProvinceDefinitionSO>();
            _lawDefinitions = lawDefinitions ?? Array.Empty<LawDefinitionSO>();
            _eventCards = eventCards ?? Array.Empty<EventCardDefinitionSO>();
        }

        public void InitializeRuntime()
        {
            if (_isInitialized)
            {
                return;
            }

            EnsureDataDefinitions();

            List<ProvinceState> provinces = BuildProvinceStates(_provinceDefinitions);
            GameState state = new GameState(provinces, new HdlLedger(_initialH, _initialD, _initialL));
            EventEngine eventEngine = new EventEngine(_eventCards);
            WeeklyTickPipeline pipeline = WeeklyTickPipeline.CreateDefault(eventEngine);

            EnsureRuntimeComponents();

            _weekControlPanel.Initialize(pipeline, state, _lawDefinitions);
            _mapView.Initialize(state.Provinces);
            _mapView.Refresh(_mapModeController.CurrentMode, state.Provinces);
            _hudPresenter.Initialize(_weekControlPanel, _mapModeController, _mapView, _tooltipPresenter);

            _isInitialized = true;
        }

        private void EnsureRuntimeComponents()
        {
            if (_weekControlPanel == null)
            {
                _weekControlPanel = CreateOrGetComponent<WeekControlPanel>("WeekControlPanel");
            }

            if (_mapModeController == null)
            {
                _mapModeController = CreateOrGetComponent<MapModeController>("MapModeController");
            }

            if (_mapView == null)
            {
                _mapView = CreateOrGetComponent<RuntimeProvinceMapView>("RuntimeProvinceMapView");
            }

            if (_tooltipPresenter == null)
            {
                _tooltipPresenter = CreateOrGetComponent<ProvinceTooltipPresenter>("ProvinceTooltipPresenter");
            }

            if (_hudPresenter == null)
            {
                _hudPresenter = CreateOrInstantiateHudPresenter();
            }
        }

        private T CreateOrGetComponent<T>(string objectName) where T : Component
        {
            T existing = GetComponentInChildren<T>();
            if (existing != null)
            {
                return existing;
            }

            GameObject child = new GameObject(objectName);
            child.transform.SetParent(transform, false);
            return child.AddComponent<T>();
        }

        private RuntimeHudPresenter CreateOrInstantiateHudPresenter()
        {
            RuntimeHudPresenter existing = GetComponentInChildren<RuntimeHudPresenter>(true);
            if (existing != null)
            {
                return existing;
            }

            GameObject prefab = Resources.Load<GameObject>(RuntimeHudPrefabPath);
            if (prefab != null)
            {
                GameObject instance = Instantiate(prefab, transform, false);
                instance.name = prefab.name;
                RuntimeHudPresenter presenter = instance.GetComponent<RuntimeHudPresenter>();
                if (presenter != null)
                {
                    return presenter;
                }
            }

            if (_allowHudRuntimeFallback)
            {
                GameObject fallback = new GameObject("RuntimeHudPresenter");
                fallback.transform.SetParent(transform, false);
                RuntimeHudPresenter presenter = fallback.AddComponent<RuntimeHudPresenter>();
                return presenter;
            }

            throw new InvalidOperationException($"HUD 프리팹을 찾을 수 없습니다: Resources/{RuntimeHudPrefabPath}");
        }

        private void EnsureDataDefinitions()
        {
            _provinceDefinitions = NormalizeDefinitions(_provinceDefinitions);
            _lawDefinitions = NormalizeDefinitions(_lawDefinitions);
            _eventCards = NormalizeDefinitions(_eventCards);

#if UNITY_EDITOR
            if (_provinceDefinitions.Length == 0)
            {
                _provinceDefinitions = LoadAssetsByPath<ProvinceDefinitionSO>("Assets/Data/Provinces");
            }

            if (_lawDefinitions.Length == 0)
            {
                _lawDefinitions = LoadAssetsByPath<LawDefinitionSO>("Assets/Data/Laws");
            }

            if (_eventCards.Length == 0)
            {
                _eventCards = LoadAssetsByPath<EventCardDefinitionSO>("Assets/Data/Events");
            }
#endif

            if (_provinceDefinitions.Length == 0)
            {
                Debug.LogWarning("런타임 초기화에 사용할 Province 데이터가 없습니다.");
            }
        }

        private static List<ProvinceState> BuildProvinceStates(IReadOnlyList<ProvinceDefinitionSO> definitions)
        {
            List<ProvinceState> states = new List<ProvinceState>();
            if (definitions == null)
            {
                return states;
            }

            for (int i = 0; i < definitions.Count; i++)
            {
                ProvinceDefinitionSO definition = definitions[i];
                if (definition == null)
                {
                    continue;
                }

                states.Add(ProvinceStateFactory.Create(definition));
            }

            return states;
        }

        private static TAsset[] NormalizeDefinitions<TAsset>(IEnumerable<TAsset> assets)
            where TAsset : UnityEngine.Object
        {
            if (assets == null)
            {
                return Array.Empty<TAsset>();
            }

            return assets
                .Where(asset => asset != null)
                .OrderBy(asset => asset.name, StringComparer.Ordinal)
                .ToArray();
        }

#if UNITY_EDITOR
        private static TAsset[] LoadAssetsByPath<TAsset>(string folderPath)
            where TAsset : UnityEngine.Object
        {
            string[] guids = AssetDatabase.FindAssets($"t:{typeof(TAsset).Name}", new[] { folderPath });
            List<TAsset> assets = new List<TAsset>(guids.Length);
            for (int i = 0; i < guids.Length; i++)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guids[i]);
                TAsset asset = AssetDatabase.LoadAssetAtPath<TAsset>(assetPath);
                if (asset != null)
                {
                    assets.Add(asset);
                }
            }

            return NormalizeDefinitions(assets);
        }
#endif
    }
}
