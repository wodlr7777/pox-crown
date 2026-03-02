namespace PoxAndCrown.Runtime.Simulation.Random
{
    public interface ISeededRandom
    {
        int NextInt(int minInclusive, int maxExclusive);
    }
}

