using System;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Laws;

namespace PoxAndCrown.Runtime.Simulation
{
    public static class SpreadPhaseSystem
    {
        public static void Apply(GameState state, LawModifiers modifiers)
        {
            for (int i = 0; i < state.Provinces.Count; i++)
            {
                ProvinceState province = state.Provinces[i];
                int densityTerm = (int)MathF.Round(0.25f * province.Density);
                int complianceTerm = (int)MathF.Round(0.20f * (100f - province.Compliance));
                int sanitationTerm = (int)MathF.Round(-0.20f * province.Sanitation);
                int delta = densityTerm + complianceTerm + sanitationTerm + modifiers.SpreadModifier;

                province.InfectionPressure = Math.Clamp(province.InfectionPressure + delta, 0, 100);
                province.RiskContributions["밀도"] = densityTerm;
                province.RiskContributions["순응도"] = complianceTerm;
                province.RiskContributions["위생"] = sanitationTerm;
                province.RiskContributions["법안확산보정"] = modifiers.SpreadModifier;
            }
        }
    }
}

