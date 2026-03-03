using System.Collections.Generic;
using NUnit.Framework;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.UI;
using UnityEngine;

namespace PoxAndCrown.Tests.EditMode
{
    public class MapModeControllerTests
    {
        [Test]
        public void SetMode_TargetMode_CurrentModeUpdated()
        {
            GameObject root = new GameObject("MapModeControllerTests");
            MapModeController controller = root.AddComponent<MapModeController>();

            controller.SetMode(MapMode.Capacity);

            Assert.AreEqual(MapMode.Capacity, controller.CurrentMode);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void SetRiskMode_AfterSetMode_CurrentModeIsRisk()
        {
            GameObject root = new GameObject("MapModeControllerTests");
            MapModeController controller = root.AddComponent<MapModeController>();
            controller.SetMode(MapMode.Capacity);

            controller.SetRiskMode();

            Assert.AreEqual(MapMode.Risk, controller.CurrentMode);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void SetCapacityMode_AfterSetMode_CurrentModeIsCapacity()
        {
            GameObject root = new GameObject("MapModeControllerTests");
            MapModeController controller = root.AddComponent<MapModeController>();
            controller.SetMode(MapMode.Risk);

            controller.SetCapacityMode();

            Assert.AreEqual(MapMode.Capacity, controller.CurrentMode);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void SetEstimatedCasesMode_AfterSetMode_CurrentModeIsEstimatedCases()
        {
            GameObject root = new GameObject("MapModeControllerTests");
            MapModeController controller = root.AddComponent<MapModeController>();
            controller.SetMode(MapMode.Risk);

            controller.SetEstimatedCasesMode();

            Assert.AreEqual(MapMode.EstimatedCases, controller.CurrentMode);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void SetTransmissionRouteMode_AfterSetMode_CurrentModeIsTransmissionRoute()
        {
            GameObject root = new GameObject("MapModeControllerTests");
            MapModeController controller = root.AddComponent<MapModeController>();
            controller.SetMode(MapMode.Capacity);

            controller.SetTransmissionRouteMode();

            Assert.AreEqual(MapMode.TransmissionRoute, controller.CurrentMode);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void SetComplianceOrderMode_AfterSetMode_CurrentModeIsComplianceOrder()
        {
            GameObject root = new GameObject("MapModeControllerTests");
            MapModeController controller = root.AddComponent<MapModeController>();
            controller.SetMode(MapMode.TransmissionRoute);

            controller.SetComplianceOrderMode();

            Assert.AreEqual(MapMode.ComplianceOrder, controller.CurrentMode);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void SetEconomicImpactMode_AfterSetMode_CurrentModeIsEconomicImpact()
        {
            GameObject root = new GameObject("MapModeControllerTests");
            MapModeController controller = root.AddComponent<MapModeController>();
            controller.SetMode(MapMode.ComplianceOrder);

            controller.SetEconomicImpactMode();

            Assert.AreEqual(MapMode.EconomicImpact, controller.CurrentMode);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void Initialize_WithProvinces_SelectsFirstProvinceAsDefault()
        {
            GameObject root = new GameObject("RuntimeProvinceMapViewTests");
            RuntimeProvinceMapView mapView = root.AddComponent<RuntimeProvinceMapView>();
            List<ProvinceState> provinces = new List<ProvinceState>
            {
                new ProvinceState { ProvinceId = "P-01" },
                new ProvinceState { ProvinceId = "P-02" }
            };

            mapView.Initialize(provinces);

            Assert.AreEqual("P-01", mapView.SelectedProvinceId);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void TrySelectProvince_InvalidProvinceId_ReturnsFalseAndKeepsSelection()
        {
            GameObject root = new GameObject("RuntimeProvinceMapViewTests");
            RuntimeProvinceMapView mapView = root.AddComponent<RuntimeProvinceMapView>();
            List<ProvinceState> provinces = new List<ProvinceState>
            {
                new ProvinceState { ProvinceId = "P-01" },
                new ProvinceState { ProvinceId = "P-02" }
            };
            mapView.Initialize(provinces);

            bool selected = mapView.TrySelectProvince("P-INVALID");

            Assert.IsFalse(selected);
            Assert.AreEqual("P-01", mapView.SelectedProvinceId);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void TrySelectProvince_ValidProvinceId_ReturnsTrueAndUpdatesSelection()
        {
            GameObject root = new GameObject("RuntimeProvinceMapViewTests");
            RuntimeProvinceMapView mapView = root.AddComponent<RuntimeProvinceMapView>();
            List<ProvinceState> provinces = new List<ProvinceState>
            {
                new ProvinceState { ProvinceId = "P-01" },
                new ProvinceState { ProvinceId = "P-02" }
            };
            mapView.Initialize(provinces);

            bool selected = mapView.TrySelectProvince("P-02");

            Assert.IsTrue(selected);
            Assert.AreEqual("P-02", mapView.SelectedProvinceId);
            Object.DestroyImmediate(root);
        }
    }
}
