using System.Collections.Generic;
using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.Simulation;

namespace PoxAndCrown.Tests.EditMode
{
    public class PortEventChainTests
    {
        [Test]
        public void Tick_PortOutbreakTriggered_ChainProgressesAcrossWeeks()
        {
            ProvinceState portProvince = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                IsPort = true,
                Phase = DiseasePhase.Outbreak,
                InfectionPressure = 50
            };

            GameState state = new GameState(new List<ProvinceState> { portProvince }, new HdlLedger(20, 20, 20));
            EventEngine engine = EventEngine.CreateForTests(EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 4));
            WeeklyTickPipeline pipeline = WeeklyTickPipeline.CreateDefault(engine);

            for (int i = 0; i < 4; i++)
            {
                pipeline.Tick(state, 100 + i);
                Assert.IsTrue(state.EventState.IsAwaitingChoice);
                Assert.IsTrue(pipeline.ResolvePendingEventChoice(state, "A"));
            }

            Assert.AreEqual(4, state.EventState.ResolvedCardIds.Count);
            Assert.IsNull(state.EventState.ActiveCardId);
            Assert.Less(state.Hdl.H, 20);
        }

        [Test]
        public void Tick_AfterChainCompletion_PortChainDoesNotRetrigger()
        {
            ProvinceState portProvince = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                IsPort = true,
                Phase = DiseasePhase.Outbreak,
                InfectionPressure = 50
            };

            GameState state = new GameState(new List<ProvinceState> { portProvince }, new HdlLedger(20, 20, 20));
            EventEngine engine = EventEngine.CreateForTests(EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 2));
            WeeklyTickPipeline pipeline = WeeklyTickPipeline.CreateDefault(engine);

            pipeline.Tick(state, 100);
            Assert.IsTrue(state.EventState.IsAwaitingChoice);
            Assert.IsTrue(pipeline.ResolvePendingEventChoice(state, "A"));

            pipeline.Tick(state, 101);
            Assert.IsTrue(state.EventState.IsAwaitingChoice);
            Assert.IsTrue(pipeline.ResolvePendingEventChoice(state, "A"));

            int resolvedCountBefore = state.EventState.ResolvedCardIds.Count;
            pipeline.Tick(state, 102);

            Assert.AreEqual(3, state.Week);
            Assert.IsFalse(state.EventState.IsAwaitingChoice);
            Assert.IsNull(state.EventState.PendingCardId);
            Assert.AreEqual(resolvedCountBefore, state.EventState.ResolvedCardIds.Count);
        }
    }
}

