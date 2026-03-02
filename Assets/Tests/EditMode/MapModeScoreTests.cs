using NUnit.Framework;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.UI;

namespace PoxAndCrown.Tests.EditMode
{
    public class MapModeScoreTests
    {
        [Test]
        public void GetModeScore_Risk_UsesInfectionPressureNormalized()
        {
            ProvinceState province = CreateProvince();
            province.InfectionPressure = 80;

            float score = ProvinceViewBinder.GetModeScore(province, MapMode.Risk);

            Assert.AreEqual(0.8f, score, 0.0001f);
        }

        [Test]
        public void GetModeScore_Capacity_UsesWeightedFormula_ExpectedNormalizedValue()
        {
            ProvinceState province = CreateProvince();
            province.IsolationBedsPer1k = 4;
            province.CareCapacityPer1k = 6;
            province.BurialCapacityPer1k = 2;

            float score = ProvinceViewBinder.GetModeScore(province, MapMode.Capacity);

            Assert.AreEqual(0.55f, score, 0.0001f);
        }

        [Test]
        public void CalculateCapacityScore_UsesWeightedFormula_ExpectedNormalizedValue()
        {
            ProvinceState province = CreateProvince();
            province.IsolationBedsPer1k = 4;
            province.CareCapacityPer1k = 6;
            province.BurialCapacityPer1k = 2;

            float score = ProvinceViewBinder.CalculateCapacityScore(province);

            Assert.AreEqual(0.55f, score, 0.0001f);
        }

        [Test]
        public void GetModeScore_NullProvince_ReturnsZero()
        {
            float score = ProvinceViewBinder.GetModeScore(null, MapMode.Risk);

            Assert.AreEqual(0f, score, 0.0001f);
        }

        private static ProvinceState CreateProvince()
        {
            return new ProvinceState
            {
                InfectionPressure = 10,
                Compliance = 50f,
                TradeExposure = 30f,
                Mobility = 30f,
                Mortality = 0.01f,
                EstimatedCasesMin = 100,
                EstimatedCasesMax = 180,
                IsolationBedsPer1k = 2,
                CareCapacityPer1k = 2,
                BurialCapacityPer1k = 2
            };
        }
    }
}
