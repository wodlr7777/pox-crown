using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.Simulation;
using UnityEngine.TestTools;

namespace PoxAndCrown.Tests.PlayMode
{
    public class VerticalSliceFlowPlayModeTests
    {
        [UnityTest]
        public IEnumerator Tick_ThreeWeeks_StateAndPhaseChanged()
        {
            ProvinceState province = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                IsPort = true,
                Phase = DiseasePhase.Suspected,
                InfectionPressure = 20,
                TradeExposure = 50f,
                Mobility = 50f,
                Density = 60f,
                Compliance = 60f,
                Sanitation = 30f,
                CareCapacityPer1k = 3
            };

            GameState state = new GameState(new List<ProvinceState> { province }, new HdlLedger(20, 20, 20));
            state.LawState.ActivateLaw(LawDefinitionSO.CreateForTests("LAW_PORT", "항만 검역", new ResourceCost(1, 0, 0), -5, -2, 0));
            EventEngine engine = EventEngine.CreateForTests(EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 4));
            WeeklyTickPipeline pipeline = WeeklyTickPipeline.CreateDefault(engine);

            pipeline.Tick(state, 11);
            Assert.IsTrue(pipeline.ResolvePendingEventChoice(state, "A"));
            pipeline.Tick(state, 12);
            Assert.IsTrue(pipeline.ResolvePendingEventChoice(state, "A"));
            pipeline.Tick(state, 13);
            Assert.IsTrue(pipeline.ResolvePendingEventChoice(state, "A"));

            yield return null;

            Assert.AreEqual(3, state.Week);
            Assert.AreNotEqual(DiseasePhase.Suspected, province.Phase);
        }

        [UnityTest]
        public IEnumerator Tick_AfterChainCompletion_DoesNotCreateNewPendingChoice()
        {
            ProvinceState province = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                IsPort = true,
                Phase = DiseasePhase.Outbreak,
                InfectionPressure = 45,
                TradeExposure = 50f,
                Mobility = 50f,
                Density = 60f,
                Compliance = 60f,
                Sanitation = 30f,
                CareCapacityPer1k = 3
            };

            GameState state = new GameState(new List<ProvinceState> { province }, new HdlLedger(20, 20, 20));
            EventEngine engine = EventEngine.CreateForTests(EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 2));
            WeeklyTickPipeline pipeline = WeeklyTickPipeline.CreateDefault(engine);

            pipeline.Tick(state, 31);
            Assert.IsTrue(state.EventState.IsAwaitingChoice);
            Assert.IsTrue(pipeline.ResolvePendingEventChoice(state, "A"));

            pipeline.Tick(state, 32);
            Assert.IsTrue(state.EventState.IsAwaitingChoice);
            Assert.IsTrue(pipeline.ResolvePendingEventChoice(state, "A"));

            int resolvedCountBefore = state.EventState.ResolvedCardIds.Count;
            pipeline.Tick(state, 33);

            yield return null;

            Assert.AreEqual(3, state.Week);
            Assert.IsFalse(state.EventState.IsAwaitingChoice);
            Assert.IsNull(state.EventState.PendingCardId);
            Assert.AreEqual(resolvedCountBefore, state.EventState.ResolvedCardIds.Count);
        }
    }
}

