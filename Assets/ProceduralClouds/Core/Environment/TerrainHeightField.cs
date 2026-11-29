using ProceduralClouds.Core.Math;
using UnityEngine;

namespace ProceduralClouds.Core.Environment
{
    /// <summary>
    /// Square grid of heights centred on the origin: gentle plains in the middle, ridged mountains
    /// around them. Each cell is two flat triangles.
    /// </summary>
    public sealed class TerrainHeightField
    {
        // NoiseField repeats every 256 cells, its table size, so the terrain does not tile visibly.
        private const int NoisePeriod = 256;
        private const int PlainsNoiseCells = 8;
        private const int PlainsOctaves = 2;
        private const int MountainOctaves = 4;

        // Different slices of the same noise keep plains and mountains uncorrelated. Both sit between
        // lattice planes, because gradient noise is exactly mid-grey on every lattice point.
        private const float PlainsSlice = 0.5f;
        private const float MountainSlice = 7.5f;

        private float[] heights = new float[0];

        /// <summary>Cells per side.</summary>
        public int Resolution { get; private set; }

        /// <summary>Side length in world units.</summary>
        public float Size { get; private set; }

        private float CellSize => Size / Resolution;

        public Vector3 Vertex(int column, int row) => new Vector3(column * CellSize - Size * 0.5f,
            heights[row * (Resolution + 1) + column], row * CellSize - Size * 0.5f);

        /// <summary>
        /// One of the two triangles of a cell, wound to face up. The upper one lies on the far (+Z) side
        /// of the diagonal that runs from the near left to the far right corner.
        /// </summary>
        public void GetCellTriangle(int column, int row, bool isUpper, out Vector3 a, out Vector3 b, out Vector3 c)
        {
            a = Vertex(column, row);
            var farCorner = Vertex(column + 1, row + 1);
            b = isUpper ? Vertex(column, row + 1) : farCorner;
            c = isUpper ? farCorner : Vertex(column + 1, row);
        }

        /// <summary>
        /// Height and face normal of the faceted surface at a world position. Positions outside the
        /// terrain use the plane of the nearest border cell.
        /// </summary>
        public void SampleSurface(float x, float z, out float height, out Vector3 normal)
        {
            var gridX = (x + Size * 0.5f) / CellSize;
            var gridZ = (z + Size * 0.5f) / CellSize;
            var column = Mathf.Clamp(Mathf.FloorToInt(gridX), 0, Resolution - 1);
            var row = Mathf.Clamp(Mathf.FloorToInt(gridZ), 0, Resolution - 1);
            GetCellTriangle(column, row, gridZ - row >= gridX - column, out var a, out var b, out var c);

            normal = Vector3.Cross(b - a, c - a).normalized;
            height = a.y - (normal.x * (x - a.x) + normal.z * (z - a.z)) / normal.y;
        }

        /// <summary>Refills the grid. Expects validated settings. Allocates only if the resolution changes.</summary>
        internal void Generate(in EnvironmentSettings settings, NoiseField noise)
        {
            Size = settings.Size;
            Resolution = settings.GridResolution;
            var pointCount = (Resolution + 1) * (Resolution + 1);
            if (heights.Length != pointCount)
            {
                heights = new float[pointCount];
            }

            for (var row = 0; row <= Resolution; row++)
            {
                for (var column = 0; column <= Resolution; column++)
                {
                    heights[row * (Resolution + 1) + column] =
                        ComputeHeight((float)column / Resolution, (float)row / Resolution, settings, noise);
                }
            }
        }

        // u and v run from 0 to 1 across the terrain.
        private static float ComputeHeight(float u, float v, in EnvironmentSettings settings, NoiseField noise)
        {
            var plains = noise.Fbm(u * PlainsNoiseCells, PlainsSlice, v * PlainsNoiseCells,
                NoisePeriod, NoisePeriod, PlainsOctaves) * settings.PlainsHeight;

            var distance = new Vector2(u - 0.5f, v - 0.5f).magnitude * settings.Size;
            var mask = Mathf.SmoothStep(0f, 1f, (distance - settings.ValleyRadius) / settings.MountainFalloff);
            if (mask <= 0f)
            {
                return plains;
            }

            var density = noise.Fbm(u * settings.MountainNoiseCells, MountainSlice, v * settings.MountainNoiseCells,
                NoisePeriod, NoisePeriod, MountainOctaves);

            // Folding the noise around its middle turns smooth hills into sharp crests.
            var ridge = 1f - Mathf.Abs(density * 2f - 1f);
            return plains + mask * Mathf.Pow(ridge, settings.MountainSharpness) * settings.MountainHeight;
        }
    }
}
