using System;
using PoxAndCrown.Runtime.Domain;

namespace PoxAndCrown.Runtime.Simulation
{
    public static class MetricUpdatePhaseSystem
    {
        public static void Apply(GameState state)
        {
            for (int i = 0; i < state.Provinces.Count; i++)
            {
                UpdateProvinceMetrics(state.Provinces[i]);
            }
        }

        public static void UpdateProvinceMetrics(ProvinceState province)
        {
            province.Phase = EvaluatePhaseTransition(province);
            int totalPopulation = province.TotalPopulation();
            float pressureRatio = province.InfectionPressure / 100f;

            province.EstimatedCasesMin = (int)MathF.Round(totalPopulation * pressureRatio * 0.05f);
            province.EstimatedCasesMax = (int)MathF.Round(totalPopulation * pressureRatio * 0.10f);
            province.Mortality = pressureRatio * 0.15f;
            province.Immunity = Math.Clamp(province.Immunity + pressureRatio * 2f, 0f, 100f);
        }

        private static DiseasePhase EvaluatePhaseTransition(ProvinceState province)
        {
            int pressure = province.InfectionPressure;

            if (province.Phase == DiseasePhase.Decline && pressure < 25)
            {
                province.ConsecutiveLowDeclineWeeks += 1;
                if (province.ConsecutiveLowDeclineWeeks >= 2)
                {
                    return DiseasePhase.Residual;
                }

                return DiseasePhase.Decline;
            }

            province.ConsecutiveLowDeclineWeeks = 0;

            if (province.Phase == DiseasePhase.Suspected && pressure >= 25)
            {
                return DiseasePhase.Outbreak;
            }

            if (province.Phase == DiseasePhase.Outbreak && pressure >= 45)
            {
                return DiseasePhase.Spread;
            }

            if (province.Phase == DiseasePhase.Spread && pressure >= 70)
            {
                return DiseasePhase.Peak;
            }

            if (province.Phase == DiseasePhase.Peak && pressure < 55)
            {
                return DiseasePhase.Decline;
            }

            return province.Phase;
        }
    }
}

