using ProceduralClouds.Core.Data;
using UnityEngine;

namespace ProceduralClouds.Tests.EditMode
{
    internal static class TestSkySettings
    {
        public static CloudSkySettings Create(int seed = 1234) => new CloudSkySettings
        {
            Seed = seed,
            BoundsSize = new Vector3(1000f, 150f, 800f),
            CondensationBaseAltitude = 120f,
            MinSeparation = 100f,
            Coverage = 0.6f,
            NoiseCells = 3,
            NoiseOctaves = 3,
            PuffCountMin = 5,
            PuffCountMax = 10,
            PuffRadiusMin = 12f,
            PuffRadiusMax = 28f,
            ClusterSpread = 0.8f,
            BottomSinkRatio = 0.3f,
            WindHeadingDegrees = 60f,
            WindSpeed = 20f,
            EdgeFadeWidth = 100f,
            MaxCloudCount = 64,
        };
    }
}
