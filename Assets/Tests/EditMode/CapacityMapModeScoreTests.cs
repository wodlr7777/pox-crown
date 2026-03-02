using NUnit.Framework;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.UI;

namespace PoxAndCrown.Tests.EditMode
{
    public class CapacityMapModeScoreTests
    {
        [Test]
        public void CalculateCapacityScore_UsesWeightedFormula_ExpectedNormalizedValue()
        {
            ProvinceState province = new ProvinceState
            {
                IsolationBedsPer1k = 4,
                CareCapacityPer1k = 6,
                BurialCapacityPer1k = 2
            };

            float score = ProvinceViewBinder.CalculateCapacityScore(province);

            Assert.AreEqual(0.55f, score, 0.001f);
        }
    }
}
