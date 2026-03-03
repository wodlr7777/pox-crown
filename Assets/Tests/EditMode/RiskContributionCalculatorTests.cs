using System.Collections.Generic;
using NUnit.Framework;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Simulation;

namespace PoxAndCrown.Tests.EditMode
{
    public class RiskContributionCalculatorTests
    {
        [Test]
        public void GetTopContributors_ThreeRequested_ReturnsSortedAndTotal()
        {
            ProvinceState province = new ProvinceState
            {
                RiskContributions = new Dictionary<string, float>
                {
                    { "밀도", 20f },
                    { "이동성", 10f },
                    { "무역", 30f },
                    { "위생", -5f }
                }
            };

            RiskContributionSummary summary = RiskContributionCalculator.GetTopContributors(province, 3);

            Assert.AreEqual(3, summary.Items.Count);
            Assert.AreEqual("무역", summary.Items[0].Name);
            Assert.AreEqual(55f, summary.Total, 0.001f);
        }

        [Test]
        public void GetTopContributors_AbsoluteTie_UsesNameOrdinalOrder()
        {
            ProvinceState province = new ProvinceState
            {
                RiskContributions = new Dictionary<string, float>
                {
                    { "Zeta", 10f },
                    { "Alpha", -10f },
                    { "Beta", 5f }
                }
            };

            RiskContributionSummary summary = RiskContributionCalculator.GetTopContributors(province, 2);

            Assert.AreEqual(2, summary.Items.Count);
            Assert.AreEqual("Alpha", summary.Items[0].Name);
            Assert.AreEqual("Zeta", summary.Items[1].Name);
        }
    }
}
