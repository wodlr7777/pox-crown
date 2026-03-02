namespace PoxAndCrown.Runtime.Simulation.Random
{
    public class SeededRandom : ISeededRandom
    {
        private readonly System.Random _random;

        public SeededRandom(int seed)
        {
            _random = new System.Random(seed);
        }

        public int NextInt(int minInclusive, int maxExclusive)
        {
            return _random.Next(minInclusive, maxExclusive);
        }
    }
}
