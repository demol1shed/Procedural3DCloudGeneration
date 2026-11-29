using UnityEngine;

namespace ProceduralClouds.Core.Data
{
    /// <summary>Plain input of the sky simulation. The simulation always works on a validated copy.</summary>
    public struct CloudSkySettings
    {
        private const float MinBoundsExtent = 10f;
        private const float MaxSamplesPerAxis = 100f;
        private const int MaxNoiseCells = 32;
        private const int MaxNoiseOctaves = 6;
        private const int MaxPuffsPerCloud = 32;
        private const float MinPuffRadius = 0.1f;
        private const float MaxBottomSinkRatio = 0.9f;
        private const float MinFadeWidth = 1f;
        private const float MaxFadeFraction = 0.49f;
        private const int CloudCountLimit = 512;

        // Smaller satellites than this could detach from the core puff and split the cluster.
        private const float MinPuffRadiusRatio = 0.3f;

        public int Seed;
        public Vector3 BoundsSize;
        public float CondensationBaseAltitude;
        public float MinSeparation;
        public float Coverage;
        public int NoiseCells;
        public int NoiseOctaves;
        public int PuffCountMin;
        public int PuffCountMax;
        public float PuffRadiusMin;
        public float PuffRadiusMax;
        public float ClusterSpread;
        public float BottomSinkRatio;
        public float WindHeadingDegrees;
        public float WindSpeed;
        public float EdgeFadeWidth;
        public int MaxCloudCount;

        /// <summary>Returns a copy with every value clamped to a range the simulation can handle.</summary>
        public CloudSkySettings Validated()
        {
            var result = this;
            result.BoundsSize = Vector3.Max(BoundsSize, Vector3.one * MinBoundsExtent);

            var longestSide = Mathf.Max(result.BoundsSize.x, result.BoundsSize.z);
            var shortestSide = Mathf.Min(result.BoundsSize.x, result.BoundsSize.z);

            // Bounds the sampler's grid and point count, whatever the sky size.
            result.MinSeparation = Mathf.Max(MinSeparation, longestSide / MaxSamplesPerAxis);
            result.Coverage = Mathf.Clamp01(Coverage);
            result.NoiseCells = Mathf.Clamp(NoiseCells, 1, MaxNoiseCells);
            result.NoiseOctaves = Mathf.Clamp(NoiseOctaves, 1, MaxNoiseOctaves);
            result.PuffCountMin = Mathf.Clamp(PuffCountMin, 1, MaxPuffsPerCloud);
            result.PuffCountMax = Mathf.Clamp(PuffCountMax, result.PuffCountMin, MaxPuffsPerCloud);
            result.PuffRadiusMax = Mathf.Max(PuffRadiusMax, MinPuffRadius);
            result.PuffRadiusMin = Mathf.Clamp(PuffRadiusMin,
                result.PuffRadiusMax * MinPuffRadiusRatio, result.PuffRadiusMax);
            result.ClusterSpread = Mathf.Clamp01(ClusterSpread);
            result.BottomSinkRatio = Mathf.Clamp(BottomSinkRatio, 0f, MaxBottomSinkRatio);
            result.WindSpeed = Mathf.Max(WindSpeed, 0f);

            // A zero-width fade would pop clouds in at the border; over half the sky none reaches full opacity.
            result.EdgeFadeWidth = Mathf.Clamp(EdgeFadeWidth, MinFadeWidth, shortestSide * MaxFadeFraction);
            result.MaxCloudCount = Mathf.Clamp(MaxCloudCount, 0, CloudCountLimit);
            return result;
        }
    }
}
