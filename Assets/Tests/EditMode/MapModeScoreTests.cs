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
        public void GetModeScore_EstimatedCases_UsesCaseToPopulationRatio()
        {
            ProvinceState province = CreateProvince();
            province.PopulationByStrata = new[] { 5000, 3000, 1500, 500 };
            province.EstimatedCasesMin = 500;
            province.EstimatedCasesMax = 700;

            float score = ProvinceViewBinder.GetModeScore(province, MapMode.EstimatedCases);

            Assert.AreEqual(0.8f, score, 0.0001f);
        }

        [Test]
        public void GetModeScore_TransmissionRoute_UsesWeightedExposureMobilityDensity()
        {
            ProvinceState province = CreateProvince();
            province.TradeExposure = 60f;
            province.Mobility = 40f;
            province.Density = 50f;
            province.IsPort = true;

            float score = ProvinceViewBinder.GetModeScore(province, MapMode.TransmissionRoute);

            Assert.AreEqual(59f / 108f, score, 0.0001f);
        }

        [Test]
        public void GetModeScore_ComplianceOrder_UsesComplianceAndPressureProxy()
        {
            ProvinceState province = CreateProvince();
            province.Compliance = 70f;
            province.InfectionPressure = 40;

            float score = ProvinceViewBinder.GetModeScore(province, MapMode.ComplianceOrder);

            Assert.AreEqual(0.67f, score, 0.0001f);
        }

        [Test]
        public void GetModeScore_EconomicImpact_UsesTradePressureComplianceProxy()
        {
            ProvinceState province = CreateProvince();
            province.TradeExposure = 60f;
            province.InfectionPressure = 40;
            province.Compliance = 55f;

            float score = ProvinceViewBinder.GetModeScore(province, MapMode.EconomicImpact);

            Assert.AreEqual(0.5f, score, 0.0001f);
        }

        [Test]
        public void CalculateEstimatedCasesScore_ZeroPopulation_ClampedWithinRange()
        {
            ProvinceState province = CreateProvince();
            province.PopulationByStrata = new[] { 0, 0, 0, 0 };
            province.EstimatedCasesMin = 8;
            province.EstimatedCasesMax = 12;

            float score = ProvinceViewBinder.CalculateEstimatedCasesScore(province);

            Assert.That(score, Is.GreaterThanOrEqualTo(0f).And.LessThanOrEqualTo(1f));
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
                Density = 40f,
                Mortality = 0.01f,
                EstimatedCasesMin = 100,
                EstimatedCasesMax = 180,
                IsolationBedsPer1k = 2,
                CareCapacityPer1k = 2,
                BurialCapacityPer1k = 2,
                PopulationByStrata = new[] { 3000, 2000, 1000, 500 }
            };
        }
    }
}
