using System;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Laws;

namespace PoxAndCrown.Runtime.Simulation
{
    public static class MitigationPhaseSystem
    {
        public static void Apply(GameState state, LawModifiers modifiers)
        {
            state.LawState.ConsumeWeeklyCosts();

            for (int i = 0; i < state.Provinces.Count; i++)
            {
                ProvinceState province = state.Provinces[i];
                int capacityMitigation = (int)MathF.Round(0.05f * province.CareCapacityPer1k);
                int sanitationMitigation = (int)MathF.Round(0.10f * province.Sanitation);
                int mitigationTotal = capacityMitigation + sanitationMitigation;

                province.InfectionPressure = Math.Clamp(province.InfectionPressure - mitigationTotal, 0, 100);
                province.Compliance = Math.Clamp(province.Compliance + modifiers.ComplianceModifier, 0f, 100f);

                province.RiskContributions["수용력완화"] = -capacityMitigation;
                province.RiskContributions["위생완화"] = -sanitationMitigation;
                province.RiskContributions["법안순응보정"] = modifiers.ComplianceModifier;
            }
        }
    }
}

