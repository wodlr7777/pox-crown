using System;
using PoxAndCrown.Runtime.Domain;

namespace PoxAndCrown.Runtime.Events
{
    [Serializable]
    public class EventEffectDefinition
    {
        public EventEffectDefinition(EventEffectType effectType, string targetProvinceId, int value, ResourceCost cost)
        {
            EffectType = effectType;
            TargetProvinceId = targetProvinceId;
            Value = value;
            Cost = cost;
        }

        public EventEffectType EffectType;
        public string TargetProvinceId;
        public int Value;
        public ResourceCost Cost;
    }
}

