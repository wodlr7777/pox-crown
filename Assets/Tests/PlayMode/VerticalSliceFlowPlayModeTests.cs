using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.Simulation;
using System.Text;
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

        [UnityTest]
        public IEnumerator Tick_ReplaySameSeedSequence_MatchesDigest()
        {
            int[] seeds = { 71, 72, 73, 74 };
            string[] choices = { "A", "A", "A", "A" };

            string firstDigest = BuildDeterministicDigest(seeds, choices);
            string secondDigest = BuildDeterministicDigest(seeds, choices);

            yield return null;

            Assert.AreEqual(firstDigest, secondDigest);
        }

        private static string BuildDeterministicDigest(IReadOnlyList<int> seeds, IReadOnlyList<string> choices)
        {
            ProvinceState province = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                IsPort = true,
                Phase = DiseasePhase.Outbreak,
                InfectionPressure = 35,
                TradeExposure = 50f,
                Mobility = 50f,
                Density = 60f,
                Compliance = 60f,
                Sanitation = 30f,
                IsolationBedsPer1k = 3,
                CareCapacityPer1k = 3,
                BurialCapacityPer1k = 2
            };

            GameState state = new GameState(new List<ProvinceState> { province }, new HdlLedger(20, 20, 20));
            EventEngine engine = EventEngine.CreateForTests(EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 3));
            WeeklyTickPipeline pipeline = WeeklyTickPipeline.CreateDefault(engine);
            int choiceCursor = 0;
            StringBuilder builder = new StringBuilder();

            for (int i = 0; i < seeds.Count; i++)
            {
                pipeline.Tick(state, seeds[i]);
                ResolvePendingChoices(pipeline, state, choices, ref choiceCursor);
                builder.AppendLine(BuildWeekDigest(state, province));
            }

            return builder.ToString();
        }

        private static void ResolvePendingChoices(
            WeeklyTickPipeline pipeline,
            GameState state,
            IReadOnlyList<string> choices,
            ref int choiceCursor)
        {
            while (state.EventState.IsAwaitingChoice)
            {
                string choiceId = choiceCursor < choices.Count
                    ? choices[choiceCursor]
                    : state.EventState.PendingChoices[0].ChoiceId;
                Assert.IsTrue(pipeline.ResolvePendingEventChoice(state, choiceId));
                choiceCursor += 1;
            }
        }

        private static string BuildWeekDigest(GameState state, ProvinceState province)
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "week={0}|pressure={1}|phase={2}|h={3}|d={4}|l={5}|resolved={6}|pending={7}|completed={8}",
                state.Week,
                province.InfectionPressure,
                province.Phase,
                state.Hdl.H,
                state.Hdl.D,
                state.Hdl.L,
                state.EventState.ResolvedCardIds.Count,
                state.EventState.PendingCardId ?? string.Empty,
                state.EventState.CompletedChainIds.Count);
        }
    }
}

