using UnityEngine;

namespace ProceduralClouds.Core.Math
{
    /// <summary>
    /// Seeded 3D gradient noise that tiles on X and Z, so the density field has no seam where
    /// the sky wraps. Coordinates are in lattice cells.
    /// </summary>
    public sealed class NoiseField
    {
        private const int TableSize = 256;
        private const int TableMask = TableSize - 1;

        // Doubled so nested lookups never need a second mask.
        private readonly int[] permutation = new int[TableSize * 2];

        public NoiseField(int seed)
        {
            Reseed(seed);
        }

        /// <summary>Rebuilds the permutation table in place.</summary>
        public void Reseed(int seed)
        {
            var rng = new DeterministicRng(seed);
            for (var i = 0; i < TableSize; i++)
            {
                permutation[i] = i;
            }

            for (var i = TableSize - 1; i > 0; i--)
            {
                var j = rng.Range(0, i + 1);
                (permutation[i], permutation[j]) = (permutation[j], permutation[i]);
            }

            for (var i = 0; i < TableSize; i++)
            {
                permutation[TableSize + i] = permutation[i];
            }
        }

        /// <summary>
        /// Fractal noise in [0, 1] that repeats every <paramref name="periodX"/> cells on X and
        /// <paramref name="periodZ"/> cells on Z. Periods are whole cells: a lattice can only tile
        /// an integer number of them.
        /// </summary>
        public float Fbm(float x, float y, float z, int periodX, int periodZ, int octaves)
        {
            var sum = 0f;
            var amplitude = 1f;
            var amplitudeSum = 0f;

            // Lacunarity is fixed at 2 so every octave keeps an integer period and still tiles.
            for (var frequency = 1; frequency <= 1 << (octaves - 1); frequency *= 2)
            {
                sum += amplitude * Sample(x * frequency, y * frequency, z * frequency,
                    periodX * frequency, periodZ * frequency);
                amplitudeSum += amplitude;
                amplitude *= 0.5f;
            }

            // Gradient noise rarely leaves ±0.5, so no halving here: this spreads values over [0, 1]
            // and keeps the coverage threshold useful across its whole range.
            return Mathf.Clamp01(0.5f + sum / amplitudeSum);
        }

        /// <summary>Single octave of signed (roughly ±1) periodic gradient noise.</summary>
        public float Sample(float x, float y, float z, int periodX, int periodZ)
        {
            var cellX = Mathf.FloorToInt(x);
            var cellY = Mathf.FloorToInt(y);
            var cellZ = Mathf.FloorToInt(z);
            var fx = x - cellX;
            var fy = y - cellY;
            var fz = z - cellZ;

            var x0 = Wrap(cellX, periodX) & TableMask;
            var x1 = Wrap(cellX + 1, periodX) & TableMask;
            var y0 = cellY & TableMask;
            var y1 = (cellY + 1) & TableMask;
            var z0 = Wrap(cellZ, periodZ) & TableMask;
            var z1 = Wrap(cellZ + 1, periodZ) & TableMask;

            var u = Fade(fx);
            var v = Fade(fy);
            var w = Fade(fz);

            var near = Mathf.Lerp(
                Mathf.Lerp(Gradient(Corner(x0, y0, z0), fx, fy, fz),
                    Gradient(Corner(x1, y0, z0), fx - 1f, fy, fz), u),
                Mathf.Lerp(Gradient(Corner(x0, y1, z0), fx, fy - 1f, fz),
                    Gradient(Corner(x1, y1, z0), fx - 1f, fy - 1f, fz), u),
                v);
            var far = Mathf.Lerp(
                Mathf.Lerp(Gradient(Corner(x0, y0, z1), fx, fy, fz - 1f),
                    Gradient(Corner(x1, y0, z1), fx - 1f, fy, fz - 1f), u),
                Mathf.Lerp(Gradient(Corner(x0, y1, z1), fx, fy - 1f, fz - 1f),
                    Gradient(Corner(x1, y1, z1), fx - 1f, fy - 1f, fz - 1f), u),
                v);

            return Mathf.Lerp(near, far, w);
        }

        private int Corner(int x, int y, int z) => permutation[permutation[permutation[x] + y] + z];

        private static int Wrap(int value, int period)
        {
            var remainder = value % period;
            return remainder < 0 ? remainder + period : remainder;
        }

        // Perlin's quintic: zero first and second derivatives at cell borders, so no visible creases.
        private static float Fade(float t) => t * t * t * (t * (t * 6f - 15f) + 10f);

        // Perlin's 12 cube-edge gradients (16 entries, 4 repeated) picked by the low hash bits.
        private static float Gradient(int hash, float x, float y, float z)
        {
            var h = hash & 15;
            var u = h < 8 ? x : y;
            var v = h < 4 ? y : h == 12 || h == 14 ? x : z;
            return ((h & 1) == 0 ? u : -u) + ((h & 2) == 0 ? v : -v);
        }
    }
}
