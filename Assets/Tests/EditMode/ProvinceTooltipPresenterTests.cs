using System.Collections.Generic;
using NUnit.Framework;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.UI;
using UnityEngine;

namespace PoxAndCrown.Tests.EditMode
{
    public class ProvinceTooltipPresenterTests
    {
        [Test]
        public void BuildTooltip_ModeSummaryAndContributors_IncludesExpectedSections()
        {
            GameObject root = new GameObject("ProvinceTooltipPresenterTests");
            ProvinceTooltipPresenter presenter = root.AddComponent<ProvinceTooltipPresenter>();
            ProvinceState province = new ProvinceState
            {
                InfectionPressure = 60,
                Compliance = 40f,
                TradeExposure = 70f,
                Mortality = 0.09f,
                RiskContributions = new Dictionary<string, float>
                {
                    { "무역", 12f },
                    { "밀도", 9f },
                    { "순응도", 7f }
                }
            };

            string tooltip = presenter.BuildTooltip(province, MapMode.EconomicDamage, 2);

            Assert.That(tooltip, Does.Contain("모드: 경제 타격"));
            Assert.That(tooltip, Does.Contain("모드 점수:"));
            Assert.That(tooltip, Does.Contain("위험 기여도 총합:"));
            Assert.That(tooltip, Does.Contain("무역:"));
            Object.DestroyImmediate(root);
        }
    }
}
