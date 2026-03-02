using NUnit.Framework;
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

            controller.SetMode(MapMode.EconomicDamage);

            Assert.AreEqual(MapMode.EconomicDamage, controller.CurrentMode);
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
    }
}
