using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.Laws;
using PoxAndCrown.Runtime.Simulation.Random;

namespace PoxAndCrown.Runtime.Simulation
{
    public class WeeklyTickPipeline
    {
        private readonly EventEngine _eventEngine;

        public WeeklyTickPipeline(EventEngine eventEngine)
        {
            _eventEngine = eventEngine;
        }

        public static WeeklyTickPipeline CreateDefault(EventEngine eventEngine)
        {
            return new WeeklyTickPipeline(eventEngine);
        }

        public void Tick(GameState state, int seed)
        {
            ISeededRandom seededRandom = new SeededRandom(seed);
            LawModifiers modifiers = LawEffectApplier.GetAggregateModifiers(state.LawState);

            state.TickHistory.Clear();

            IngressPhaseSystem.Apply(state, seededRandom, modifiers);
            state.TickHistory.Add("Ingress");

            SpreadPhaseSystem.Apply(state, modifiers);
            state.TickHistory.Add("Spread");

            MitigationPhaseSystem.Apply(state, modifiers);
            state.TickHistory.Add("Mitigation");

            MetricUpdatePhaseSystem.Apply(state);
            state.TickHistory.Add("Metrics");

            _eventEngine?.ProcessWeek(state, seededRandom);
            state.TickHistory.Add("Event");

            state.Week += 1;
        }
    }
}

