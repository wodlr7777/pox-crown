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
        public void GetModeScore_EstimatedCases_UsesAverageAndClamps()
        {
            ProvinceState province = CreateProvince();
            province.EstimatedCasesMin = 2000;
            province.EstimatedCasesMax = 2200;

            float score = ProvinceViewBinder.GetModeScore(province, MapMode.EstimatedCases);

            Assert.AreEqual(1f, score, 0.0001f);
        }

        [Test]
        public void GetModeScore_TransmissionRoute_UsesTradeMobilityAdjacencyPort()
        {
            ProvinceState province = CreateProvince();
            province.TradeExposure = 60f;
            province.Mobility = 40f;
            province.IsPort = true;
            province.AdjacentProvinceIds.Add("A");
            province.AdjacentProvinceIds.Add("B");

            float score = ProvinceViewBinder.GetModeScore(province, MapMode.TransmissionRoute);

            Assert.AreEqual(0.58f, score, 0.0001f);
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
        public void GetModeScore_OrderSecurity_UsesComplianceAndRiskInversion()
        {
            ProvinceState province = CreateProvince();
            province.Compliance = 70f;
            province.InfectionPressure = 40;

            float score = ProvinceViewBinder.GetModeScore(province, MapMode.OrderSecurity);

            Assert.AreEqual(0.67f, score, 0.0001f);
        }

        [Test]
        public void GetModeScore_EconomicDamage_UsesCompositeFormula()
        {
            ProvinceState province = CreateProvince();
            province.InfectionPressure = 50;
            province.TradeExposure = 40f;
            province.Compliance = 60f;
            province.Mortality = 0.06f;

            float score = ProvinceViewBinder.GetModeScore(province, MapMode.EconomicDamage);

            Assert.AreEqual(0.43f, score, 0.0001f);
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
                EstimatedCasesMax = 180
            };
        }
    }
}
