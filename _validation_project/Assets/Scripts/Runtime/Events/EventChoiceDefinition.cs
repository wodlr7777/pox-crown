using System;
using System.Collections.Generic;

namespace PoxAndCrown.Runtime.Events
{
    [Serializable]
    public class EventChoiceDefinition
    {
        public EventChoiceDefinition(string choiceId, string label, string nextCardId, List<EventEffectDefinition> effects)
        {
            ChoiceId = choiceId;
            Label = label;
            NextCardId = nextCardId;
            Effects = effects ?? new List<EventEffectDefinition>();
        }

        public string ChoiceId;
        public string Label;
        public string NextCardId;
        public List<EventEffectDefinition> Effects = new List<EventEffectDefinition>();
    }
}

