using System.Collections.Generic;
using ProceduralClouds.Core.Data;
using ProceduralClouds.Core.Math;
using UnityEngine;

namespace ProceduralClouds.Core.Simulation
{
    /// <summary>Headless, deterministic sky: decides where clouds are, what shape they have and how they drift.</summary>
    public sealed class CloudSkySimulation
    {
        private const int NoiseStream = 0;
        private const int PlacementStream = 1;
        private const int BlueprintStream = 2;

        // Between two lattice planes: gradient noise is exactly mid-grey on every lattice point.
        private const float DensitySliceHeight = 0.5f;

        private readonly List<CloudData> clouds = new List<CloudData>();
        private readonly List<PuffData> puffs = new List<PuffData>();
        private readonly List<Vector2> candidates = new List<Vector2>();
        private readonly PoissonSampler sampler = new PoissonSampler();
        private readonly NoiseField noise = new NoiseField(0);

        private Vector2 windVelocity;
        private Vector2 windOffset;
        private float edgeFadeWidth;

        public CloudSkySimulation(CloudSkySettings settings)
        {
            Generate(settings);
        }

        public SkyBounds Bounds { get; private set; }

        public WindState Wind => new WindState(windVelocity, windOffset);

        public IReadOnlyList<CloudData> Clouds => clouds;

        /// <summary>Puffs of all clouds; each cloud owns a contiguous range.</summary>
        public IReadOnlyList<PuffData> Puffs => puffs;

        /// <summary>Rebuilds the sky. Accumulated wind drift is kept, so tuning values does not rewind it.</summary>
        public void Generate(CloudSkySettings requested)
        {
            var settings = requested.Validated();
            Bounds = new SkyBounds(settings.BoundsSize, settings.CondensationBaseAltitude);

            var heading = settings.WindHeadingDegrees * Mathf.Deg2Rad;
            windVelocity = new Vector2(Mathf.Sin(heading), Mathf.Cos(heading)) * settings.WindSpeed;
            windOffset = LifecycleUpdater.WrapPosition(windOffset, Bounds.HorizontalSize);
            edgeFadeWidth = settings.EdgeFadeWidth;

            PlaceClouds(settings);
            UpdateCloudStates();
        }

        /// <summary>Advances the wind. Allocates nothing.</summary>
        public void Tick(float deltaTime)
        {
            // Wrapping the accumulated offset keeps float precision during long sessions.
            windOffset = LifecycleUpdater.WrapPosition(windOffset + windVelocity * deltaTime, Bounds.HorizontalSize);
            UpdateCloudStates();
        }

        private void PlaceClouds(in CloudSkySettings settings)
        {
            clouds.Clear();
            puffs.Clear();

            var size = Bounds.HorizontalSize;
            noise.Reseed(DeterministicRng.Hash(settings.Seed, NoiseStream));
            var rng = new DeterministicRng(DeterministicRng.Hash(settings.Seed, PlacementStream));
            sampler.Sample(size.x, size.y, settings.MinSeparation, ref rng, candidates);

            // Random order, so the cloud cap does not favour the region the sampler started in.
            Shuffle(candidates, ref rng);

            // Candidates do not depend on coverage, so changing it adds or removes clouds
            // without reshaping the ones that stay.
            var blueprintSeed = DeterministicRng.Hash(settings.Seed, BlueprintStream);
            for (var i = 0; i < candidates.Count && clouds.Count < settings.MaxCloudCount; i++)
            {
                if (!IsCloudy(candidates[i], settings))
                {
                    continue;
                }

                var puffStart = puffs.Count;
                var footprint = CloudBlueprintGenerator.Generate(
                    DeterministicRng.Hash(blueprintSeed, i), settings, puffs);
                clouds.Add(new CloudData(candidates[i], footprint, puffStart, puffs.Count - puffStart));
            }
        }

        private bool IsCloudy(Vector2 position, in CloudSkySettings settings)
        {
            if (settings.Coverage >= 1f)
            {
                return true;
            }

            var size = Bounds.HorizontalSize;

            // Whole cells per axis keep the field tileable, so the frequency setting moves in steps.
            var cellsX = settings.NoiseCells;
            var cellsZ = Mathf.Max(1, Mathf.RoundToInt(cellsX * size.y / size.x));
            var density = noise.Fbm(position.x / size.x * cellsX, DensitySliceHeight,
                position.y / size.y * cellsZ, cellsX, cellsZ, settings.NoiseOctaves);

            return density > 1f - settings.Coverage;
        }

        private void UpdateCloudStates()
        {
            var size = Bounds.HorizontalSize;
            for (var i = 0; i < clouds.Count; i++)
            {
                var position = LifecycleUpdater.WrapPosition(clouds[i].AnchorPosition + windOffset, size);
                var fade = LifecycleUpdater.ComputeEdgeFade(position, size, edgeFadeWidth);
                clouds[i] = clouds[i].WithMotion(Bounds.ToWorld(position), fade);
            }
        }

        private static void Shuffle(List<Vector2> points, ref DeterministicRng rng)
        {
            for (var i = points.Count - 1; i > 0; i--)
            {
                var j = rng.Range(0, i + 1);
                (points[i], points[j]) = (points[j], points[i]);
            }
        }
    }
}
