using UnityEngine;

namespace ProceduralClouds.Core.Environment
{
    /// <summary>Plain input of the environment layout. The layout always works on a validated copy.</summary>
    public struct EnvironmentSettings
    {
        private const float MinSize = 100f;
        private const int MinGridResolution = 8;
        private const int MaxGridResolution = 256;
        private const float MinMountainFalloff = 1f;
        private const int MaxMountainNoiseCells = 32;
        private const float MinSharpness = 0.5f;
        private const float MaxSharpness = 6f;
        private const float MaxSeparationsPerSide = 200f;
        private const float MinObjectSize = 0.1f;
        private const int TreeCountLimit = 10000;
        private const int RockCountLimit = 2000;

        public int Seed;

        /// <summary>Side length of the square terrain, centred on the world origin.</summary>
        public float Size;

        /// <summary>Terrain cells per side.</summary>
        public int GridResolution;

        public float PlainsHeight;

        /// <summary>Distance from the origin at which the mountains start to rise.</summary>
        public float ValleyRadius;

        /// <summary>Distance over which the mountains reach their full height.</summary>
        public float MountainFalloff;

        public float MountainHeight;
        public int MountainNoiseCells;
        public float MountainSharpness;
        public float TreeMinSeparation;
        public float ForestCoverage;
        public float TreeLineHeight;
        public float TreeMaxSlopeDegrees;
        public float TreeHeightMin;
        public float TreeHeightMax;
        public int MaxTreeCount;
        public float RockMinSeparation;
        public float RockChance;
        public float RockSizeMin;
        public float RockSizeMax;
        public int MaxRockCount;

        /// <summary>Returns a copy with every value clamped to a range the layout can handle.</summary>
        public EnvironmentSettings Validated()
        {
            var result = this;
            result.Size = Mathf.Max(Size, MinSize);
            result.GridResolution = Mathf.Clamp(GridResolution, MinGridResolution, MaxGridResolution);
            result.PlainsHeight = Mathf.Max(PlainsHeight, 0f);
            result.ValleyRadius = Mathf.Max(ValleyRadius, 0f);
            result.MountainFalloff = Mathf.Max(MountainFalloff, MinMountainFalloff);
            result.MountainHeight = Mathf.Max(MountainHeight, 0f);
            result.MountainNoiseCells = Mathf.Clamp(MountainNoiseCells, 1, MaxMountainNoiseCells);
            result.MountainSharpness = Mathf.Clamp(MountainSharpness, MinSharpness, MaxSharpness);

            // Bounds the number of placement candidates, whatever the terrain size.
            var minSeparation = result.Size / MaxSeparationsPerSide;
            result.TreeMinSeparation = Mathf.Max(TreeMinSeparation, minSeparation);
            result.RockMinSeparation = Mathf.Max(RockMinSeparation, minSeparation);

            result.ForestCoverage = Mathf.Clamp01(ForestCoverage);
            result.TreeMaxSlopeDegrees = Mathf.Clamp(TreeMaxSlopeDegrees, 0f, 90f);
            result.TreeHeightMin = Mathf.Max(TreeHeightMin, MinObjectSize);
            result.TreeHeightMax = Mathf.Max(TreeHeightMax, result.TreeHeightMin);
            result.MaxTreeCount = Mathf.Clamp(MaxTreeCount, 0, TreeCountLimit);
            result.RockChance = Mathf.Clamp01(RockChance);
            result.RockSizeMin = Mathf.Max(RockSizeMin, MinObjectSize);
            result.RockSizeMax = Mathf.Max(RockSizeMax, result.RockSizeMin);
            result.MaxRockCount = Mathf.Clamp(MaxRockCount, 0, RockCountLimit);
            return result;
        }
    }
}
