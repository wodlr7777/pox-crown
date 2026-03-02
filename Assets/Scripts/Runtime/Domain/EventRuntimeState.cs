using System;
using System.Collections.Generic;
using PoxAndCrown.Runtime.Events;

namespace PoxAndCrown.Runtime.Domain
{
    public class EventRuntimeState
    {
        public string ActiveCardId { get; set; }

        public string PendingCardId { get; set; }

        public bool IsAwaitingChoice => !string.IsNullOrWhiteSpace(PendingCardId);

        public List<EventChoiceDefinition> PendingChoices { get; } = new List<EventChoiceDefinition>();

        public List<string> ResolvedCardIds { get; } = new List<string>();

        public void ClearPending()
        {
            PendingCardId = null;
            PendingChoices.Clear();
        }
    }
}
