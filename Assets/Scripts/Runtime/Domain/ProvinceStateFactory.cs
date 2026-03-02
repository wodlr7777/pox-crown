using PoxAndCrown.Runtime.Data;

namespace PoxAndCrown.Runtime.Domain
{
    public static class ProvinceStateFactory
    {
        public static ProvinceState Create(ProvinceDefinitionSO definition)
        {
            ProvinceState state = new ProvinceState
            {
                ProvinceId = definition.ProvinceId,
                DisplayName = definition.DisplayName,
                PopulationByStrata = definition.PopulationByStrata,
                Urbanization = definition.Urbanization,
                Density = definition.Density,
                Sanitation = definition.Sanitation,
                TradeExposure = definition.TradeExposure,
                Mobility = definition.Mobility,
                Compliance = definition.Compliance,
                IsolationBedsPer1k = definition.IsolationBedsPer1k,
                CareCapacityPer1k = definition.CareCapacityPer1k,
                BurialCapacityPer1k = definition.BurialCapacityPer1k,
                IsPort = definition.IsPort
            };

            for (int i = 0; i < definition.AdjacentProvinceIds.Count; i++)
            {
                state.AdjacentProvinceIds.Add(definition.AdjacentProvinceIds[i]);
            }

            return state;
        }
    }
}

