using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.Laws;
using PoxAndCrown.Runtime.Simulation.Random;
using System;

namespace PoxAndCrown.Runtime.Simulation
{
    public class WeeklyTickPipeline
    {
        private readonly EventEngine _eventEngine;
        private readonly IWeeklyPhaseSystem _ingressPhaseSystem;
        private readonly IWeeklyPhaseSystem _spreadPhaseSystem;
        private readonly IWeeklyPhaseSystem _mitigationPhaseSystem;
        private readonly IWeeklyPhaseSystem _metricUpdatePhaseSystem;

        public WeeklyTickPipeline(
            EventEngine eventEngine,
            IWeeklyPhaseSystem ingressPhaseSystem,
            IWeeklyPhaseSystem spreadPhaseSystem,
            IWeeklyPhaseSystem mitigationPhaseSystem,
            IWeeklyPhaseSystem metricUpdatePhaseSystem)
        {
            _eventEngine = eventEngine;
            _ingressPhaseSystem = ingressPhaseSystem;
            _spreadPhaseSystem = spreadPhaseSystem;
            _mitigationPhaseSystem = mitigationPhaseSystem;
            _metricUpdatePhaseSystem = metricUpdatePhaseSystem;
        }

        public static WeeklyTickPipeline CreateDefault(EventEngine eventEngine)
        {
            return new WeeklyTickPipeline(
                eventEngine,
                new IngressWeeklyPhaseSystem(),
                new SpreadWeeklyPhaseSystem(),
                new MitigationWeeklyPhaseSystem(),
                new MetricUpdateWeeklyPhaseSystem());
        }

        public void Tick(GameState state, int seed)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (state.EventState.IsAwaitingChoice)
            {
                throw new InvalidOperationException("이벤트 선택이 완료되지 않아 다음 주로 진행할 수 없습니다.");
            }

            ISeededRandom seededRandom = new SeededRandom(seed);
            LawModifiers modifiers = LawEffectApplier.GetAggregateModifiers(state.LawState);

            state.TickHistory.Clear();

            _ingressPhaseSystem.Apply(state, seededRandom, modifiers);
            state.TickHistory.Add("Ingress");

            _spreadPhaseSystem.Apply(state, seededRandom, modifiers);
            state.TickHistory.Add("Spread");

            _mitigationPhaseSystem.Apply(state, seededRandom, modifiers);
            state.TickHistory.Add("Mitigation");

            _metricUpdatePhaseSystem.Apply(state, seededRandom, modifiers);
            state.TickHistory.Add("Metrics");

            _eventEngine?.TryStartWeekEvent(state, seededRandom);
            state.TickHistory.Add("Event");

            state.Week += 1;
        }

        public bool ResolvePendingEventChoice(GameState state, string choiceId)
        {
            if (_eventEngine == null)
            {
                return false;
            }

            return _eventEngine.ApplyPlayerChoice(state, choiceId);
        }
    }
}
