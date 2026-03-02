using System.Collections.Generic;

namespace PoxAndCrown.Runtime.Domain
{
    public class EventRuntimeState
    {
        public string ActiveCardId { get; set; }

        public List<string> ResolvedCardIds { get; } = new List<string>();
    }
}

