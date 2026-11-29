using System.Collections.Generic;
using ProceduralClouds.Core.Math;
using UnityEngine;

namespace ProceduralClouds.Core.Environment
{
    /// <summary>Headless, deterministic ground: the terrain heights and where trees and rocks stand.</summary>
    public sealed class EnvironmentLayout
    {
        private const int HeightStream = 0;
        private const int ForestStream = 1;
        private const int TreeStream = 2;
        private const int RockStream = 3;

        private const int NoisePeriod = 256;
        private const int ForestNoiseCells = 12;
        private const int ForestOctaves = 3;
        private const float ForestSlice = 0.5f;

        private readonly List<ScatterInstance> trees = new List<ScatterInstance>();
        private readonly List<ScatterInstance> rocks = new List<ScatterInstance>();
        private readonly List<Vector2> candidates = new List<Vector2>();
        private readonly PoissonSampler sampler = new PoissonSampler();
        private readonly NoiseField noise = new NoiseField(0);

        public TerrainHeightField Terrain { get; } = new TerrainHeightField();

        public IReadOnlyList<ScatterInstance> Trees => trees;

        public IReadOnlyList<ScatterInstance> Rocks => rocks;

        public void Generate(EnvironmentSettings requested)
        {
            var settings = requested.Validated();
            noise.Reseed(DeterministicRng.Hash(settings.Seed, HeightStream));
            Terrain.Generate(settings, noise);
            PlaceTrees(settings);
            PlaceRocks(settings);
        }

        private void PlaceTrees(in EnvironmentSettings settings)
        {
            noise.Reseed(DeterministicRng.Hash(settings.Seed, ForestStream));
            var instanceSeed = Scatter(settings, TreeStream, settings.TreeMinSeparation);
            var minNormalY = Mathf.Cos(settings.TreeMaxSlopeDegrees * Mathf.Deg2Rad);

            trees.Clear();
            for (var i = 0; i < candidates.Count && trees.Count < settings.MaxTreeCount; i++)
            {
                var point = candidates[i];
                var forest = noise.Fbm(point.x / settings.Size * ForestNoiseCells, ForestSlice,
                    point.y / settings.Size * ForestNoiseCells, NoisePeriod, NoisePeriod, ForestOctaves);
                if (forest <= 1f - settings.ForestCoverage)
                {
                    continue;
                }

                var position = Seat(point, out var normal);
                if (position.y >= settings.TreeLineHeight || normal.y < minNormalY)
                {
                    continue;
                }

                var rng = new DeterministicRng(DeterministicRng.Hash(instanceSeed, i));
                trees.Add(CreateInstance(position, settings.TreeHeightMin, settings.TreeHeightMax, ref rng));
            }
        }

        private void PlaceRocks(in EnvironmentSettings settings)
        {
            var instanceSeed = Scatter(settings, RockStream, settings.RockMinSeparation);

            rocks.Clear();
            for (var i = 0; i < candidates.Count && rocks.Count < settings.MaxRockCount; i++)
            {
                var rng = new DeterministicRng(DeterministicRng.Hash(instanceSeed, i));
                if (rng.NextFloat01() >= settings.RockChance)
                {
                    continue;
                }

                var position = Seat(candidates[i], out _);
                rocks.Add(CreateInstance(position, settings.RockSizeMin, settings.RockSizeMax, ref rng));
            }
        }

        // Fills the candidate list in random order, so a count limit does not favour one region, and
        // returns the seed the instances derive theirs from.
        private int Scatter(in EnvironmentSettings settings, int stream, float minSeparation)
        {
            var streamSeed = DeterministicRng.Hash(settings.Seed, stream);
            var rng = new DeterministicRng(streamSeed);
            sampler.Sample(settings.Size, settings.Size, minSeparation, ref rng, candidates);
            rng.Shuffle(candidates);
            return streamSeed;
        }

        // Candidates run from 0 to the terrain size; the terrain is centred on the origin.
        private Vector3 Seat(Vector2 candidate, out Vector3 normal)
        {
            var x = candidate.x - Terrain.Size * 0.5f;
            var z = candidate.y - Terrain.Size * 0.5f;
            Terrain.SampleSurface(x, z, out var height, out normal);
            return new Vector3(x, height, z);
        }

        private static ScatterInstance CreateInstance(Vector3 position, float minScale, float maxScale,
            ref DeterministicRng rng)
        {
            var yaw = rng.Range(0f, 360f);
            var scale = rng.Range(minScale, maxScale);
            return new ScatterInstance(position, yaw, scale, (int)rng.NextUInt());
        }
    }
}
