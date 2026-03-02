using System.Collections.Generic;
using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.Simulation;
using PoxAndCrown.Runtime.UI;
using UnityEngine;

namespace PoxAndCrown.Tests.EditMode
{
    public class WeekControlPanelGuardTests
    {
        [Test]
        public void NextWeek_NotInitialized_ReturnsFalse()
        {
            GameObject root = new GameObject("WeekControlPanelGuardTests_NotInitialized");
            WeekControlPanel panel = root.AddComponent<WeekControlPanel>();

            bool result = panel.NextWeek();

            Assert.IsFalse(result);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void NextWeek_AwaitingChoice_ReturnsFalseAndWeekUnchanged()
        {
            (GameObject root, WeekControlPanel panel, GameState state) = CreateInitializedPanel("WeekControlPanelGuardTests_AwaitingChoice");

            Assert.IsTrue(panel.NextWeek());
            Assert.IsTrue(state.EventState.IsAwaitingChoice);
            int weekBeforeBlockedTick = state.Week;

            bool blockedResult = panel.NextWeek();

            Assert.IsFalse(blockedResult);
            Assert.AreEqual(weekBeforeBlockedTick, state.Week);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void SelectEventChoice_NoPendingChoice_ReturnsFalse()
        {
            (GameObject root, WeekControlPanel panel, GameState state) = CreateInitializedPanel("WeekControlPanelGuardTests_NoPendingChoice");
            Assert.IsFalse(state.EventState.IsAwaitingChoice);

            bool result = panel.SelectEventChoice("A");

            Assert.IsFalse(result);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void SelectEventChoice_InvalidChoice_ReturnsFalse()
        {
            (GameObject root, WeekControlPanel panel, GameState state) = CreateInitializedPanel("WeekControlPanelGuardTests_InvalidChoice");
            Assert.IsTrue(panel.NextWeek());
            Assert.IsTrue(state.EventState.IsAwaitingChoice);

            bool result = panel.SelectEventChoice("INVALID");

            Assert.IsFalse(result);
            Assert.IsTrue(state.EventState.IsAwaitingChoice);
            Object.DestroyImmediate(root);
        }

        private static (GameObject root, WeekControlPanel panel, GameState state) CreateInitializedPanel(string rootName)
        {
            ProvinceState province = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                IsPort = true,
                Phase = DiseasePhase.Outbreak,
                InfectionPressure = 45
            };

            GameState state = new GameState(new List<ProvinceState> { province }, new HdlLedger(20, 20, 20));
            EventEngine engine = EventEngine.CreateForTests(EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 2));
            WeeklyTickPipeline pipeline = WeeklyTickPipeline.CreateDefault(engine);

            GameObject root = new GameObject(rootName);
            WeekControlPanel panel = root.AddComponent<WeekControlPanel>();
            panel.Initialize(pipeline, state);
            return (root, panel, state);
        }
    }
}
