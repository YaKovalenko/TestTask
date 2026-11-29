using System;

namespace Core.RandomServiceModule.Scripts
{
    public class RandomService : IRandomService
    {
        private Random _random;

        public RandomService(int seed)
        {
            _random = new Random(seed);
        }

        public float GetRandomFloatValueFromZeroToOne() => 
            (float)_random.NextDouble();

    }
}