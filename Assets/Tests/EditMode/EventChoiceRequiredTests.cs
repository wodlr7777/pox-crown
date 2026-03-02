using System.Collections.Generic;
using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.Simulation;

namespace PoxAndCrown.Tests.EditMode
{
    public class EventChoiceRequiredTests
    {
        [Test]
        public void Tick_WhenAwaitingEventChoice_ThrowsInvalidOperationException()
        {
            ProvinceState province = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                IsPort = true,
                Phase = DiseasePhase.Outbreak,
                InfectionPressure = 40
            };

            GameState state = new GameState(new List<ProvinceState> { province }, new HdlLedger(20, 20, 20));
            EventEngine engine = EventEngine.CreateForTests(EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 2));
            WeeklyTickPipeline pipeline = WeeklyTickPipeline.CreateDefault(engine);

            pipeline.Tick(state, 100);

            Assert.IsTrue(state.EventState.IsAwaitingChoice);
            Assert.Throws<System.InvalidOperationException>(() => pipeline.Tick(state, 101));
        }

        [Test]
        public void ResolvePendingEventChoice_ValidChoice_AdvancesToNextCard()
        {
            ProvinceState province = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                IsPort = true,
                Phase = DiseasePhase.Outbreak,
                InfectionPressure = 40
            };

            GameState state = new GameState(new List<ProvinceState> { province }, new HdlLedger(20, 20, 20));
            EventEngine engine = EventEngine.CreateForTests(EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 2));
            WeeklyTickPipeline pipeline = WeeklyTickPipeline.CreateDefault(engine);

            pipeline.Tick(state, 200);
            bool resolved = pipeline.ResolvePendingEventChoice(state, "A");

            Assert.IsTrue(resolved);
            Assert.IsFalse(state.EventState.IsAwaitingChoice);
            Assert.AreEqual("PORT_CHAIN_A_CARD_2", state.EventState.ActiveCardId);
            Assert.AreEqual(1, state.EventState.ResolvedCardIds.Count);
        }
    }
}

