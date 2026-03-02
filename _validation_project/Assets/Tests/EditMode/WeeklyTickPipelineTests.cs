using System.Collections.Generic;
using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.Laws;
using PoxAndCrown.Runtime.Simulation;

namespace PoxAndCrown.Tests.EditMode
{
    public class WeeklyTickPipelineTests
    {
        [Test]
        public void Tick_StateUpdatedInWeeklyOrder_ExpectedSequenceAndWeek()
        {
            ProvinceState province = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                IsPort = true,
                Phase = DiseasePhase.Outbreak,
                InfectionPressure = 10,
                TradeExposure = 50f,
                Mobility = 40f,
                Density = 60f,
                Compliance = 70f,
                Sanitation = 20f,
                CareCapacityPer1k = 3
            };

            GameState state = new GameState(new List<ProvinceState> { province }, new HdlLedger(30, 30, 30));
            LawDefinitionSO law = LawDefinitionSO.CreateForTests(
                "LAW_PORT_QUARANTINE",
                "항만 검역",
                new ResourceCost(1, 0, 0),
                -5,
                -3,
                0);
            state.LawState.ActivateLaw(law);

            EventEngine engine = EventEngine.CreateForTests(EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 4));
            WeeklyTickPipeline pipeline = WeeklyTickPipeline.CreateDefault(engine);

            pipeline.Tick(state, 12345);

            CollectionAssert.AreEqual(
                new[] { "Ingress", "Spread", "Mitigation", "Metrics", "Event" },
                state.TickHistory);
            Assert.AreEqual(1, state.Week);
            Assert.Greater(province.InfectionPressure, 10);
        }
    }
}

