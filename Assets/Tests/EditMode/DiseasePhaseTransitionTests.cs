using NUnit.Framework;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Simulation;

namespace PoxAndCrown.Tests.EditMode
{
    public class DiseasePhaseTransitionTests
    {
        [TestCase(25, DiseasePhase.Suspected, DiseasePhase.Outbreak)]
        [TestCase(45, DiseasePhase.Outbreak, DiseasePhase.Spread)]
        [TestCase(70, DiseasePhase.Spread, DiseasePhase.Peak)]
        public void EvaluatePhaseTransition_ThresholdReached_MovesToNextPhase(
            int pressure,
            DiseasePhase initial,
            DiseasePhase expected)
        {
            ProvinceState province = new ProvinceState
            {
                InfectionPressure = pressure,
                Phase = initial
            };

            MetricUpdatePhaseSystem.UpdateProvinceMetrics(province);

            Assert.AreEqual(expected, province.Phase);
        }

        [Test]
        public void EvaluatePhaseTransition_DeclineStayedLowTwoWeeks_BecomesResidual()
        {
            ProvinceState province = new ProvinceState
            {
                InfectionPressure = 20,
                Phase = DiseasePhase.Decline,
                ConsecutiveLowDeclineWeeks = 1
            };

            MetricUpdatePhaseSystem.UpdateProvinceMetrics(province);

            Assert.AreEqual(DiseasePhase.Residual, province.Phase);
        }
    }
}

