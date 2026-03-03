using System.Collections.Generic;
using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.Simulation;

namespace PoxAndCrown.Tests.EditMode
{
    public class WeeklyReplayDeterminismTests
    {
        [Test]
        public void Replay_SameSeedsAndChoices_SnapshotsAreIdentical()
        {
            int[] seeds = { 4101, 4102, 4103, 4104 };
            string[] choices = { "A", "A", "A", "A" };

            string firstDigest = DeterministicReplayRunner.RunDigest(
                CreateInitialState,
                CreatePipeline,
                seeds,
                choices);
            string secondDigest = DeterministicReplayRunner.RunDigest(
                CreateInitialState,
                CreatePipeline,
                seeds,
                choices);

            Assert.AreEqual(firstDigest, secondDigest);
        }

        [Test]
        public void Replay_OneSeedChanged_SnapshotDiffers()
        {
            int[] baselineSeeds = { 5201, 5202, 5203, 5204 };
            int[] changedSeeds = { 5201, 5202, 9153, 5204 };
            string[] choices = { "A", "A", "A", "A" };

            string baselineDigest = DeterministicReplayRunner.RunDigest(
                CreateInitialState,
                CreatePipeline,
                baselineSeeds,
                choices);
            string changedDigest = DeterministicReplayRunner.RunDigest(
                CreateInitialState,
                CreatePipeline,
                changedSeeds,
                choices);

            Assert.AreNotEqual(baselineDigest, changedDigest);
        }

        private static GameState CreateInitialState()
        {
            ProvinceState portProvince = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                IsPort = true,
                Phase = DiseasePhase.Outbreak,
                InfectionPressure = 38,
                TradeExposure = 52f,
                Mobility = 44f,
                Density = 61f,
                Compliance = 57f,
                Sanitation = 34f,
                IsolationBedsPer1k = 3,
                CareCapacityPer1k = 4,
                BurialCapacityPer1k = 2
            };

            ProvinceState inlandProvince = new ProvinceState
            {
                ProvinceId = "P-INLAND-01",
                IsPort = false,
                Phase = DiseasePhase.Suspected,
                InfectionPressure = 22,
                TradeExposure = 20f,
                Mobility = 36f,
                Density = 48f,
                Compliance = 66f,
                Sanitation = 42f,
                IsolationBedsPer1k = 2,
                CareCapacityPer1k = 3,
                BurialCapacityPer1k = 2
            };

            GameState state = new GameState(new List<ProvinceState> { portProvince, inlandProvince }, new HdlLedger(40, 40, 40));
            LawDefinitionSO law = LawDefinitionSO.CreateForTests(
                "LAW_PORT_QUARANTINE",
                "항만 검역",
                new ResourceCost(1, 0, 0),
                -4,
                -2,
                0);
            state.LawState.ActivateLaw(law);

            return state;
        }

        private static WeeklyTickPipeline CreatePipeline()
        {
            EventEngine engine = EventEngine.CreateForTests(EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 3));
            return WeeklyTickPipeline.CreateDefault(engine);
        }
    }
}
