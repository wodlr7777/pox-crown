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
            if (state == null)
            {
                return "표시할 지역 정보가 없습니다.";
            }

            RiskContributionSummary summary = RiskContributionCalculator.GetTopContributors(state, topN);
            StringBuilder builder = new StringBuilder();
            builder.AppendLine($"질병 단계: {TranslatePhase(state.Phase)}");
            builder.AppendLine($"Infection Pressure: {state.InfectionPressure}");
            builder.AppendLine($"추정 감염자: {state.EstimatedCasesMin} ~ {state.EstimatedCasesMax}");
            builder.AppendLine($"순응도: {state.Compliance:0.0}");
            builder.AppendLine($"격리/치료/매장 수용력: {state.IsolationBedsPer1k} / {state.CareCapacityPer1k} / {state.BurialCapacityPer1k}");
            builder.AppendLine($"위험 기여도 총합: {summary.Total:0.0}");

            for (int i = 0; i < summary.Items.Count; i++)
            {
                builder.AppendLine($"{summary.Items[i].Name}: {summary.Items[i].Value:0.0}");
            }

            return builder.ToString();
        }

        private static string TranslatePhase(DiseasePhase phase)
        {
            switch (phase)
            {
                case DiseasePhase.Suspected:
                    return "의심";
                case DiseasePhase.Outbreak:
                    return "발병";
                case DiseasePhase.Spread:
                    return "확산";
                case DiseasePhase.Peak:
                    return "정점";
                case DiseasePhase.Decline:
                    return "감소";
                case DiseasePhase.Residual:
                    return "잔존";
                default:
                    return phase.ToString();
            }
        }
    }
}
