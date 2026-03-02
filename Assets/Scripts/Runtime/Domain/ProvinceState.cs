using System.Collections.Generic;

namespace PoxAndCrown.Runtime.Domain
{
    public class ProvinceState
    {
        public string ProvinceId { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public int[] PopulationByStrata { get; set; } = new int[4];

        public float Urbanization { get; set; }

        public float Density { get; set; }

        public float Sanitation { get; set; }

        public float TradeExposure { get; set; }

        public float Mobility { get; set; }

        public DiseasePhase Phase { get; set; } = DiseasePhase.Suspected;

        public int InfectionPressure { get; set; }

        public int EstimatedCasesMin { get; set; }

        public int EstimatedCasesMax { get; set; }

        public float Mortality { get; set; }

        public float Immunity { get; set; }

        public float Compliance { get; set; } = 50f;

        public int IsolationBedsPer1k { get; set; }

        public int CareCapacityPer1k { get; set; }

        public int BurialCapacityPer1k { get; set; }

        public bool IsPort { get; set; }

        public int ConsecutiveLowDeclineWeeks { get; set; }

        public List<string> AdjacentProvinceIds { get; } = new List<string>();

        public Dictionary<string, float> RiskContributions { get; set; } = new Dictionary<string, float>();

        public int TotalPopulation()
        {
            if (PopulationByStrata == null || PopulationByStrata.Length == 0)
            {
                return 0;
            }

            int total = 0;
            for (int i = 0; i < PopulationByStrata.Length; i++)
            {
                total += PopulationByStrata[i];
            }

            return total;
        }
    }
}

