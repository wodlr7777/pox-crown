using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Laws;
using PoxAndCrown.Runtime.Simulation.Random;

namespace PoxAndCrown.Runtime.Simulation
{
    public interface IWeeklyPhaseSystem
    {
        void Apply(GameState state, ISeededRandom seededRandom, LawModifiers modifiers);
    }

    public sealed class IngressWeeklyPhaseSystem : IWeeklyPhaseSystem
    {
        public void Apply(GameState state, ISeededRandom seededRandom, LawModifiers modifiers)
        {
            IngressPhaseSystem.Apply(state, seededRandom, modifiers);
        }
    }

    public sealed class SpreadWeeklyPhaseSystem : IWeeklyPhaseSystem
    {
        public void Apply(GameState state, ISeededRandom seededRandom, LawModifiers modifiers)
        {
            SpreadPhaseSystem.Apply(state, modifiers);
        }
    }

    public sealed class MitigationWeeklyPhaseSystem : IWeeklyPhaseSystem
    {
        public void Apply(GameState state, ISeededRandom seededRandom, LawModifiers modifiers)
        {
            MitigationPhaseSystem.Apply(state, modifiers);
        }
    }

    public sealed class MetricUpdateWeeklyPhaseSystem : IWeeklyPhaseSystem
    {
        public void Apply(GameState state, ISeededRandom seededRandom, LawModifiers modifiers)
        {
            MetricUpdatePhaseSystem.Apply(state);
        }
    }
}
