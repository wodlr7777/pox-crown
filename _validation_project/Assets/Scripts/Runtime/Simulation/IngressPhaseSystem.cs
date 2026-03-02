using System;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Laws;
using PoxAndCrown.Runtime.Simulation.Random;

namespace PoxAndCrown.Runtime.Simulation
{
    public static class IngressPhaseSystem
    {
        public static void Apply(GameState state, ISeededRandom seededRandom, LawModifiers modifiers)
        {
            for (int i = 0; i < state.Provinces.Count; i++)
            {
                ProvinceState province = state.Provinces[i];
                int tradeTerm = (int)MathF.Round(0.30f * province.TradeExposure);
                int mobilityTerm = (int)MathF.Round(0.20f * province.Mobility);
                int randomTerm = seededRandom.NextInt(0, 9);
                int delta = tradeTerm + mobilityTerm + randomTerm + modifiers.IngressModifier;

                province.InfectionPressure = Math.Clamp(province.InfectionPressure + delta, 0, 100);
                province.RiskContributions["무역"] = tradeTerm;
                province.RiskContributions["이동성"] = mobilityTerm;
                province.RiskContributions["유입난수"] = randomTerm;
                province.RiskContributions["법안유입보정"] = modifiers.IngressModifier;
            }
        }
    }
}

