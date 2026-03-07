using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.Simulation;
using PoxAndCrown.Runtime.UI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PoxAndCrown.Tests.EditMode
{
    public class RuntimeHudPresenterBindingTests
    {
        [Test]
        public void Initialize_AutoBuildDisabledAndReferencesMissing_ThrowsInvalidOperationException()
        {
            GameObject root = new GameObject("RuntimeHudPresenterBindingTests");
            RuntimeHudPresenter presenter = root.AddComponent<RuntimeHudPresenter>();
            SetPrivateField(presenter, "_autoBuildUi", false);

            (WeekControlPanel panel, MapModeController mapModeController, RuntimeProvinceMapView mapView, ProvinceTooltipPresenter tooltipPresenter) =
                CreateRuntimeDependencies(root);

            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
                presenter.Initialize(panel, mapModeController, mapView, tooltipPresenter));

            Assert.That(exception.Message, Does.Contain("HUD"));
            Object.DestroyImmediate(root);
        }

        [Test]
        public void Initialize_AutoBuildEnabled_CreatesFallbackWithoutFontException()
        {
            GameObject root = new GameObject("RuntimeHudPresenterFallbackTests");
            RuntimeHudPresenter presenter = root.AddComponent<RuntimeHudPresenter>();
            SetPrivateField(presenter, "_autoBuildUi", true);

            (WeekControlPanel panel, MapModeController mapModeController, RuntimeProvinceMapView mapView, ProvinceTooltipPresenter tooltipPresenter) =
                CreateRuntimeDependencies(root);

            Assert.DoesNotThrow(() => presenter.Initialize(panel, mapModeController, mapView, tooltipPresenter));
            Assert.That(presenter.CurrentEventStatusText, Does.Contain("이벤트 상태:"));
            Object.DestroyImmediate(root);
        }

        private static (WeekControlPanel panel, MapModeController mapModeController, RuntimeProvinceMapView mapView, ProvinceTooltipPresenter tooltipPresenter)
            CreateRuntimeDependencies(GameObject root)
        {
            ProvinceState province = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                DisplayName = "항만 주 1",
                IsPort = true,
                Phase = DiseasePhase.Outbreak,
                InfectionPressure = 40,
                Compliance = 50f,
                IsolationBedsPer1k = 3,
                CareCapacityPer1k = 4,
                BurialCapacityPer1k = 2
            };

            GameState state = new GameState(new List<ProvinceState> { province }, new HdlLedger(20, 20, 20));
            EventEngine eventEngine = EventEngine.CreateForTests(Array.Empty<EventCardDefinitionSO>());
            WeeklyTickPipeline pipeline = WeeklyTickPipeline.CreateDefault(eventEngine);

            WeekControlPanel panel = root.AddComponent<WeekControlPanel>();
            panel.Initialize(pipeline, state, Array.Empty<LawDefinitionSO>());

            MapModeController mapModeController = root.AddComponent<MapModeController>();
            RuntimeProvinceMapView mapView = root.AddComponent<RuntimeProvinceMapView>();
            mapView.Initialize(state.Provinces);
            ProvinceTooltipPresenter tooltipPresenter = root.AddComponent<ProvinceTooltipPresenter>();
            return (panel, mapModeController, mapView, tooltipPresenter);
        }

        private static void SetPrivateField<T>(object target, string fieldName, T value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"{target.GetType().Name}.{fieldName} 비공개 필드가 필요합니다.");
            field.SetValue(target, value);
        }
    }
}
