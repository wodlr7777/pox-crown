using System.Collections.Generic;
using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.Simulation.Random;

namespace PoxAndCrown.Tests.EditMode
{
    public class EventEngineEdgeCaseTests
    {
        [Test]
        public void TryStartWeekEvent_NoOutbreakPort_DoesNotCreatePendingChoice()
        {
            GameState state = CreateState(DiseasePhase.Suspected, 20);
            EventEngine engine = EventEngine.CreateForTests(EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 2));

            engine.TryStartWeekEvent(state, new SeededRandom(100));

            Assert.IsFalse(state.EventState.IsAwaitingChoice);
            Assert.IsNull(state.EventState.PendingCardId);
            Assert.AreEqual(0, state.EventState.PendingChoices.Count);
        }

        [Test]
        public void TryStartWeekEvent_AwaitingChoice_KeepsExistingPending()
        {
            GameState state = CreateState(DiseasePhase.Outbreak, 60);
            EventEngine engine = EventEngine.CreateForTests(EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 2));
            state.EventState.PendingCardId = "EXISTING_CARD";
            state.EventState.PendingChoices.Add(new EventChoiceDefinition("X", "기존 선택", null, new List<EventEffectDefinition>()));

            engine.TryStartWeekEvent(state, new SeededRandom(101));

            Assert.AreEqual("EXISTING_CARD", state.EventState.PendingCardId);
            Assert.AreEqual(1, state.EventState.PendingChoices.Count);
            Assert.AreEqual("X", state.EventState.PendingChoices[0].ChoiceId);
        }

        [Test]
        public void ApplyPlayerChoice_MissingPendingCard_ReturnsFalseAndClearsPending()
        {
            GameState state = CreateState(DiseasePhase.Outbreak, 60);
            EventEngine engine = EventEngine.CreateForTests(EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 2));
            state.EventState.PendingCardId = "MISSING_CARD";
            state.EventState.PendingChoices.Add(new EventChoiceDefinition("A", "임시 선택", null, new List<EventEffectDefinition>()));

            bool result = engine.ApplyPlayerChoice(state, "A");

            Assert.IsFalse(result);
            Assert.IsFalse(state.EventState.IsAwaitingChoice);
            Assert.IsNull(state.EventState.PendingCardId);
            Assert.AreEqual(0, state.EventState.PendingChoices.Count);
        }

        [Test]
        public void TryStartWeekEvent_CompletedPortChain_DoesNotActivateRoot()
        {
            GameState state = CreateState(DiseasePhase.Outbreak, 60);
            EventEngine engine = EventEngine.CreateForTests(EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 2));

            engine.TryStartWeekEvent(state, new SeededRandom(201));
            Assert.IsTrue(state.EventState.IsAwaitingChoice);
            Assert.IsTrue(engine.ApplyPlayerChoice(state, "A"));

            engine.TryStartWeekEvent(state, new SeededRandom(202));
            Assert.IsTrue(state.EventState.IsAwaitingChoice);
            Assert.IsTrue(engine.ApplyPlayerChoice(state, "A"));

            engine.TryStartWeekEvent(state, new SeededRandom(203));

            Assert.IsFalse(state.EventState.IsAwaitingChoice);
            Assert.IsNull(state.EventState.PendingCardId);
        }

        private static GameState CreateState(DiseasePhase phase, int infectionPressure)
        {
            ProvinceState province = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                IsPort = true,
                Phase = phase,
                InfectionPressure = infectionPressure
            };

            return new GameState(new List<ProvinceState> { province }, new HdlLedger(20, 20, 20));
        }
    }
}
