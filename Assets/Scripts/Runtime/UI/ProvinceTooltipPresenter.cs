using System.Text;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Simulation;
using UnityEngine;

namespace PoxAndCrown.Runtime.UI
{
    public class ProvinceTooltipPresenter : MonoBehaviour
    {
        public string BuildTooltip(ProvinceState state, int topN = 3)
        {
            RiskContributionSummary summary = RiskContributionCalculator.GetTopContributors(state, topN);
            StringBuilder builder = new StringBuilder();
            builder.AppendLine($"위험 기여도 총합: {summary.Total:0.0}");

            for (int i = 0; i < summary.Items.Count; i++)
            {
                builder.AppendLine($"{summary.Items[i].Name}: {summary.Items[i].Value:0.0}");
            }

            return builder.ToString();
        }
    }
}
