using System;
using PoxAndCrown.Runtime.Domain;

namespace PoxAndCrown.Runtime.Events
{
    public class EventEffectInterpreter
    {
        private readonly HdlLedger _hdl;

        public EventEffectInterpreter(HdlLedger hdl)
        {
            _hdl = hdl;
        }

        public void ApplyEffect(EventEffectDefinition effect, ProvinceState targetProvince)
        {
            if (effect == null)
            {
                throw new ArgumentNullException(nameof(effect));
            }

            _hdl.Spend(effect.Cost);

            if (targetProvince == null)
            {
                return;
            }

            switch (effect.EffectType)
            {
                case EventEffectType.AdjustInfectionPressure:
                    targetProvince.InfectionPressure = Math.Clamp(targetProvince.InfectionPressure + effect.Value, 0, 100);
                    break;
                case EventEffectType.AdjustCompliance:
                    targetProvince.Compliance = Math.Clamp(targetProvince.Compliance + effect.Value, 0f, 100f);
                    break;
            }
        }
    }
}

