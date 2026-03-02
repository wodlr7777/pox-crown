using System.Collections.Generic;
using PoxAndCrown.Runtime.Laws;

namespace PoxAndCrown.Runtime.Domain
{
    public class GameState
    {
        public GameState(List<ProvinceState> provinces, HdlLedger hdl)
        {
            Provinces = provinces ?? new List<ProvinceState>();
            Hdl = hdl;
            LawState = new LawRuntimeState(Hdl);
            EventState = new EventRuntimeState();
        }

        public int Week { get; set; }

        public List<string> TickHistory { get; } = new List<string>();

        public List<ProvinceState> Provinces { get; }

        public HdlLedger Hdl { get; }

        public LawRuntimeState LawState { get; }

        public EventRuntimeState EventState { get; }
    }
}

