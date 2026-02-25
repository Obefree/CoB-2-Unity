using System;

namespace CoB.Core
{
    // Deterministic RNG (Mulberry32-ish) for reproducible simulations/tests.
    public sealed class Rng
    {
        private uint _a;

        public Rng(uint seed)
        {
            _a = seed == 0 ? 1u : seed;
        }

        public float Next01()
        {
            unchecked
            {
                _a += 0x6D2B79F5;
                uint t = _a;
                t = (uint)((t ^ (t >> 15)) * (1 | (int)t));
                t ^= t + (uint)((t ^ (t >> 7)) * (61 | (int)t));
                t ^= t >> 14;
                return (t & 0xFFFFFF) / (float)0x1000000;
            }
        }

        public int NextInt(int maxExclusive)
        {
            if (maxExclusive <= 0) return 0;
            return (int)(Next01() * maxExclusive);
        }
    }
}

