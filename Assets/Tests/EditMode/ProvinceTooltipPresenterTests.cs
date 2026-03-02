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
        public void BuildTooltip_TopContributors_IncludesExpectedSections()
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

            string tooltip = presenter.BuildTooltip(province, 2);

            Assert.That(tooltip, Does.Contain("위험 기여도 총합:"));
            Assert.That(tooltip, Does.Contain("무역:"));
            Assert.That(tooltip, Does.Contain("밀도:"));
            Object.DestroyImmediate(root);
        }
    }
}
