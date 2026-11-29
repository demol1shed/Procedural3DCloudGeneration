using ProceduralClouds.Core.Environment;

namespace ProceduralClouds.Tests.EditMode
{
    internal static class TestEnvironmentSettings
    {
        /// <summary>A small terrain, so the brute-force spacing check stays fast.</summary>
        public static EnvironmentSettings Create(int seed = 1) => new EnvironmentSettings
        {
            Seed = seed,
            Size = 800f,
            GridResolution = 32,
            PlainsHeight = 15f,
            ValleyRadius = 200f,
            MountainFalloff = 100f,
            MountainHeight = 200f,
            MountainNoiseCells = 6,
            MountainSharpness = 2f,
            TreeMinSeparation = 20f,
            ForestCoverage = 0.5f,
            TreeLineHeight = 90f,
            TreeMaxSlopeDegrees = 30f,
            TreeHeightMin = 8f,
            TreeHeightMax = 16f,
            MaxTreeCount = 2000,
            RockMinSeparation = 60f,
            RockChance = 0.3f,
            RockSizeMin = 3f,
            RockSizeMax = 10f,
            MaxRockCount = 300,
        };
    }
}
