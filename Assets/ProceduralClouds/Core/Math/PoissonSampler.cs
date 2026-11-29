using System.Collections.Generic;
using UnityEngine;

namespace ProceduralClouds.Core.Math
{
    /// <summary>
    /// Bridson Poisson-disc sampling on a torus: opposite edges are neighbours. Wind shifts every
    /// cloud by the same wrapped offset, so spacing that holds across the edges holds forever.
    /// Buffers are reused between calls.
    /// </summary>
    public sealed class PoissonSampler
    {
        private const int AttemptsPerPoint = 30;
        private const float DiagonalToSide = 0.70710678f;

        private readonly List<int> activePoints = new List<int>();
        private int[] grid = new int[0];
        private int columns;
        private int rows;
        private float width;
        private float depth;

        /// <summary>
        /// Fills <paramref name="output"/> with points in [0, width] x [0, depth] that are at least
        /// <paramref name="minSeparation"/> apart. All three sizes must be positive.
        /// </summary>
        public void Sample(float areaWidth, float areaDepth, float minSeparation, ref DeterministicRng rng,
            List<Vector2> output)
        {
            PrepareGrid(areaWidth, areaDepth, minSeparation);
            output.Clear();
            activePoints.Clear();
            Accept(new Vector2(rng.Range(0f, width), rng.Range(0f, depth)), output);

            while (activePoints.Count > 0)
            {
                var slot = rng.Range(0, activePoints.Count);
                if (TrySpawnAround(output[activePoints[slot]], minSeparation, ref rng, output))
                {
                    continue;
                }

                activePoints[slot] = activePoints[activePoints.Count - 1];
                activePoints.RemoveAt(activePoints.Count - 1);
            }
        }

        private void PrepareGrid(float areaWidth, float areaDepth, float minSeparation)
        {
            width = areaWidth;
            depth = areaDepth;

            // A cell diagonal no longer than the separation means one point per cell at most.
            // Rounding the cell count up keeps whole cells across the wrap.
            var maxCellSide = minSeparation * DiagonalToSide;
            columns = Mathf.CeilToInt(width / maxCellSide);
            rows = Mathf.CeilToInt(depth / maxCellSide);

            if (grid.Length < columns * rows)
            {
                grid = new int[columns * rows];
            }

            System.Array.Clear(grid, 0, grid.Length);
        }

        private bool TrySpawnAround(Vector2 origin, float minSeparation, ref DeterministicRng rng,
            List<Vector2> output)
        {
            for (var attempt = 0; attempt < AttemptsPerPoint; attempt++)
            {
                var angle = rng.Range(0f, 2f * Mathf.PI);
                var distance = rng.Range(minSeparation, 2f * minSeparation);
                var candidate = new Vector2(
                    Mathf.Repeat(origin.x + Mathf.Cos(angle) * distance, width),
                    Mathf.Repeat(origin.y + Mathf.Sin(angle) * distance, depth));

                if (HasNeighbourWithin(candidate, minSeparation, output))
                {
                    continue;
                }

                Accept(candidate, output);
                return true;
            }

            return false;
        }

        private void Accept(Vector2 point, List<Vector2> output)
        {
            output.Add(point);
            activePoints.Add(output.Count - 1);

            // 0 marks an empty cell, so indices are stored off by one.
            grid[CellRow(point) * columns + CellColumn(point)] = output.Count;
        }

        private bool HasNeighbourWithin(Vector2 candidate, float minSeparation, List<Vector2> output)
        {
            var reachX = Mathf.CeilToInt(minSeparation * columns / width);
            var reachZ = Mathf.CeilToInt(minSeparation * rows / depth);
            var column = CellColumn(candidate);
            var row = CellRow(candidate);

            for (var dz = -reachZ; dz <= reachZ; dz++)
            {
                var wrappedRow = ((row + dz) % rows + rows) % rows;
                for (var dx = -reachX; dx <= reachX; dx++)
                {
                    var wrappedColumn = ((column + dx) % columns + columns) % columns;
                    var stored = grid[wrappedRow * columns + wrappedColumn];
                    if (stored != 0 &&
                        ToroidalSqrDistance(candidate, output[stored - 1]) < minSeparation * minSeparation)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // Mathf.Repeat can return the upper limit itself after float rounding, hence the Min.
        private int CellColumn(Vector2 point) => Mathf.Min((int)(point.x / width * columns), columns - 1);

        private int CellRow(Vector2 point) => Mathf.Min((int)(point.y / depth * rows), rows - 1);

        private float ToroidalSqrDistance(Vector2 a, Vector2 b)
        {
            var dx = Mathf.Abs(a.x - b.x);
            var dz = Mathf.Abs(a.y - b.y);
            dx = Mathf.Min(dx, width - dx);
            dz = Mathf.Min(dz, depth - dz);
            return dx * dx + dz * dz;
        }
    }
}
