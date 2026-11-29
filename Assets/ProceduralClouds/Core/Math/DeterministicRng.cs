using System.Collections.Generic;

namespace ProceduralClouds.Core.Math
{
    /// <summary>
    /// Allocation-free SplitMix64 generator. Owned here because <c>System.Random</c> does not
    /// guarantee the same sequence across .NET runtimes.
    /// </summary>
    public struct DeterministicRng
    {
        private const ulong GoldenGamma = 0x9E3779B97F4A7C15UL;
        private const float UnitFloatScale = 1f / (1 << 24);

        private ulong state;

        public DeterministicRng(int seed) : this((ulong)(uint)seed)
        {
        }

        private DeterministicRng(ulong seed)
        {
            state = seed;
        }

        /// <summary>Derives an independent seed, so one consumer's draws never shift another's.</summary>
        public static int Hash(int seed, int index)
        {
            var rng = new DeterministicRng(((ulong)(uint)seed << 32) | (uint)index);
            return (int)rng.NextUInt();
        }

        public uint NextUInt()
        {
            state += GoldenGamma;
            var z = state;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return (uint)((z ^ (z >> 31)) >> 32);
        }

        /// <summary>Uniform in [0, 1). Uses 24 bits, the precision of a float mantissa.</summary>
        public float NextFloat01() => (NextUInt() >> 8) * UnitFloatScale;

        /// <summary>Uniform between the two limits.</summary>
        public float Range(float min, float max) => min + (max - min) * NextFloat01();

        /// <summary>Uniform integer in [min, maxExclusive). Multiply-shift maps 32 bits onto the span.</summary>
        public int Range(int min, int maxExclusive) =>
            min + (int)(((ulong)NextUInt() * (ulong)(maxExclusive - min)) >> 32);

        /// <summary>Reorders the items in place (Fisher-Yates).</summary>
        public void Shuffle<T>(IList<T> items)
        {
            for (var i = items.Count - 1; i > 0; i--)
            {
                var j = Range(0, i + 1);
                (items[i], items[j]) = (items[j], items[i]);
            }
        }
    }
}
