using System.Collections.Generic;
using ProceduralClouds.Core.Data;
using ProceduralClouds.Core.Math;
using UnityEngine;

namespace ProceduralClouds.Core.Simulation
{
    /// <summary>Builds the puff cluster of one cloud: a large core with shrinking satellites around it.</summary>
    public static class CloudBlueprintGenerator
    {
        private const float GoldenAngle = 2.39996323f;
        private const float AngleJitter = 0.4f;
        private const float MinDistanceJitter = 0.8f;
        private const float ShrinkJitter = 0.15f;

        /// <summary>
        /// Appends the puffs to <paramref name="output"/> and returns the cloud's footprint radius.
        /// Expects validated settings.
        /// </summary>
        public static float Generate(int cloudSeed, in CloudSkySettings settings, List<PuffData> output)
        {
            var rng = new DeterministicRng(cloudSeed);
            var count = rng.Range(settings.PuffCountMin, settings.PuffCountMax + 1);
            var spin = rng.Range(0f, 2f * Mathf.PI);
            var footprint = settings.PuffRadiusMax;
            output.Add(CreatePuff(Vector2.zero, settings.PuffRadiusMax, settings.BottomSinkRatio));

            for (var i = 1; i < count; i++)
            {
                // Square root spreads satellites evenly over the disc; the golden angle keeps them from lining up.
                var ring = Mathf.Sqrt((float)i / (count - 1));
                var angle = spin + i * GoldenAngle + rng.Range(-AngleJitter, AngleJitter);

                // Never beyond the core radius, so every satellite overlaps the core.
                var distance = ring * rng.Range(MinDistanceJitter, 1f) *
                               settings.ClusterSpread * settings.PuffRadiusMax;

                // Shrinking outwards gives the dome silhouette.
                var shrink = Mathf.Clamp01(ring + rng.Range(-ShrinkJitter, ShrinkJitter));
                var radius = Mathf.Lerp(settings.PuffRadiusMax, settings.PuffRadiusMin, shrink);

                var offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
                output.Add(CreatePuff(offset, radius, settings.BottomSinkRatio));
                footprint = Mathf.Max(footprint, distance + radius);
            }

            return footprint;
        }

        // Each puff dips the same fraction of its radius below the base, ready to be flattened there.
        private static PuffData CreatePuff(Vector2 offset, float radius, float bottomSinkRatio) =>
            new PuffData(new Vector3(offset.x, radius * (1f - bottomSinkRatio), offset.y), radius);
    }
}
