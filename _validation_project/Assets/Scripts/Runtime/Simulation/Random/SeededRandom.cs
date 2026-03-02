using System;

namespace PoxAndCrown.Runtime.Simulation.Random
{
    public class SeededRandom : ISeededRandom
    {
        private readonly Random _random;

        public SeededRandom(int seed)
        {
            _random = new Random(seed);
        }

        public int NextInt(int minInclusive, int maxExclusive)
        {
            return _random.Next(minInclusive, maxExclusive);
        }
    }
}

