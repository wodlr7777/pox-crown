using System;
using System.Collections.Generic;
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
    public class WeekControlPanelLawActivationTests
    {
        [Test]
        public void ActivateLaw_NotInitialized_ReturnsFalse()
        {
            GameObject root = new GameObject("WeekControlPanelLawActivationTests_NotInitialized");
            WeekControlPanel panel = root.AddComponent<WeekControlPanel>();

            bool result = panel.ActivateLaw("LAW_PORT_QUARANTINE");

            Assert.IsFalse(result);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void ActivateLaw_UnknownLawId_ReturnsFalse()
        {
            LawDefinitionSO[] laws =
            {
                LawDefinitionSO.CreateForTests("LAW_A", "법안 A", new ResourceCost(1, 0, 0), -2, -1, 0)
            };
            (GameObject root, WeekControlPanel panel, GameState state) = CreateInitializedPanel(
                "WeekControlPanelLawActivationTests_UnknownLaw",
                10,
                10,
                10,
                laws);

            bool result = panel.ActivateLaw("LAW_UNKNOWN");

            Assert.IsFalse(result);
            Assert.AreEqual(0, state.LawState.ActiveLaws.Count);
            Cleanup(root, laws);
        }

        [Test]
        public void ActivateLaw_InsufficientResources_ReturnsFalse()
        {
            LawDefinitionSO[] laws =
            {
                LawDefinitionSO.CreateForTests("LAW_A", "법안 A", new ResourceCost(2, 0, 0), -2, -1, 0)
            };
            (GameObject root, WeekControlPanel panel, GameState state) = CreateInitializedPanel(
                "WeekControlPanelLawActivationTests_InsufficientResources",
                1,
                10,
                10,
                laws);

            bool result = panel.ActivateLaw("LAW_A");

            Assert.IsFalse(result);
            Assert.AreEqual(0, state.LawState.ActiveLaws.Count);
            Assert.AreEqual(1, state.Hdl.H);
            Cleanup(root, laws);
        }

        [Test]
        public void ActivateLaw_ValidLaw_ConsumesHdlAndRegistersActiveLaw()
        {
            LawDefinitionSO[] laws =
            {
                LawDefinitionSO.CreateForTests("LAW_A", "법안 A", new ResourceCost(1, 2, 0), -2, -1, 0)
            };
            (GameObject root, WeekControlPanel panel, GameState state) = CreateInitializedPanel(
                "WeekControlPanelLawActivationTests_ValidLaw",
                10,
                10,
                10,
                laws);

            bool result = panel.ActivateLaw("LAW_A");

            Assert.IsTrue(result);
            Assert.AreEqual(1, state.LawState.ActiveLaws.Count);
            Assert.AreEqual("LAW_A", state.LawState.ActiveLaws[0].LawId);
            Assert.AreEqual(9, state.Hdl.H);
            Assert.AreEqual(8, state.Hdl.D);
            Assert.AreEqual(10, state.Hdl.L);
            Cleanup(root, laws);
        }

        [Test]
        public void ActivateLaw_AlreadyActive_ReturnsFalse()
        {
            LawDefinitionSO[] laws =
            {
                LawDefinitionSO.CreateForTests("LAW_A", "법안 A", new ResourceCost(1, 0, 0), -2, -1, 0)
            };
            (GameObject root, WeekControlPanel panel, GameState state) = CreateInitializedPanel(
                "WeekControlPanelLawActivationTests_AlreadyActive",
                10,
                10,
                10,
                laws);

            Assert.IsTrue(panel.ActivateLaw("LAW_A"));
            bool secondResult = panel.ActivateLaw("LAW_A");

            Assert.IsFalse(secondResult);
            Assert.AreEqual(1, state.LawState.ActiveLaws.Count);
            Assert.AreEqual(9, state.Hdl.H);
            Cleanup(root, laws);
        }

        [Test]
        public void Initialize_WithLaws_ExposesAvailableLaws()
        {
            LawDefinitionSO[] laws =
            {
                LawDefinitionSO.CreateForTests("LAW_B", "법안 B", new ResourceCost(0, 1, 0), 0, -1, 0),
                LawDefinitionSO.CreateForTests("LAW_A", "법안 A", new ResourceCost(1, 0, 0), -2, 0, 0)
            };
            (GameObject root, WeekControlPanel panel, GameState state) = CreateInitializedPanel(
                "WeekControlPanelLawActivationTests_ExposesAvailableLaws",
                10,
                10,
                10,
                laws);

            Assert.AreEqual(2, panel.AvailableLaws.Count);
            Assert.IsNotNull(state);
            Cleanup(root, laws);
        }

        private static (GameObject root, WeekControlPanel panel, GameState state) CreateInitializedPanel(
            string rootName,
            int h,
            int d,
            int l,
            IReadOnlyList<LawDefinitionSO> laws)
        {
            ProvinceState province = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                IsPort = true,
                Phase = DiseasePhase.Outbreak,
                InfectionPressure = 45
            };

            GameState state = new GameState(new List<ProvinceState> { province }, new HdlLedger(h, d, l));
            EventEngine engine = EventEngine.CreateForTests(Array.Empty<EventCardDefinitionSO>());
            WeeklyTickPipeline pipeline = WeeklyTickPipeline.CreateDefault(engine);

            GameObject root = new GameObject(rootName);
            WeekControlPanel panel = root.AddComponent<WeekControlPanel>();
            panel.Initialize(pipeline, state, laws);
            return (root, panel, state);
        }

        private static void Cleanup(GameObject root, IReadOnlyList<LawDefinitionSO> laws)
        {
            Object.DestroyImmediate(root);
            if (laws == null)
            {
                return;
            }

            for (int i = 0; i < laws.Count; i++)
            {
                Object.DestroyImmediate(laws[i]);
            }
        }
    }
}
