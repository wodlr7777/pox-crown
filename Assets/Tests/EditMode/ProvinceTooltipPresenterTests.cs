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
                ProvinceId = "P-PORT-01",
                DisplayName = "항만 주 1",
                Phase = DiseasePhase.Outbreak,
                InfectionPressure = 60,
                EstimatedCasesMin = 12,
                EstimatedCasesMax = 24,
                Compliance = 40f,
                TradeExposure = 70f,
                Mortality = 0.09f,
                IsolationBedsPer1k = 3,
                CareCapacityPer1k = 4,
                BurialCapacityPer1k = 2,
                RiskContributions = new Dictionary<string, float>
                {
                    { "무역", 12f },
                    { "밀도", 9f },
                    { "순응도", 7f }
                }
            };

            string tooltip = presenter.BuildTooltip(province, 2);

            Assert.That(tooltip, Does.Contain("질병 단계:"));
            Assert.That(tooltip, Does.Contain("Infection Pressure: 60"));
            Assert.That(tooltip, Does.Contain("추정 감염자: 12 ~ 24"));
            Assert.That(tooltip, Does.Contain("순응도: 40.0"));
            Assert.That(tooltip, Does.Contain("격리/치료/매장 수용력: 3 / 4 / 2"));
            Assert.That(tooltip, Does.Contain("위험 기여도 총합:"));
            Assert.That(tooltip, Does.Contain("무역:"));
            Assert.That(tooltip, Does.Contain("밀도:"));
            Object.DestroyImmediate(root);
        }
    }
}
