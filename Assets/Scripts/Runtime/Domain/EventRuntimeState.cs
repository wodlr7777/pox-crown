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

        public List<string> CompletedChainIds { get; } = new List<string>();

        public void ClearPending()
        {
            PendingCardId = null;
            PendingChoices.Clear();
        }

        public bool IsChainCompleted(string chainId)
        {
            if (string.IsNullOrWhiteSpace(chainId))
            {
                return false;
            }

            for (int i = 0; i < CompletedChainIds.Count; i++)
            {
                if (string.Equals(CompletedChainIds[i], chainId, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        public void MarkChainCompleted(string chainId)
        {
            if (string.IsNullOrWhiteSpace(chainId) || IsChainCompleted(chainId))
            {
                return;
            }

            CompletedChainIds.Add(chainId);
        }
    }
}
