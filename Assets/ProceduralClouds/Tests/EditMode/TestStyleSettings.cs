using ProceduralClouds.Rendering.LowPoly;
using UnityEngine;

namespace ProceduralClouds.Tests.EditMode
{
    internal static class TestStyleSettings
    {
        public static LowPolyCloudSettings Create() => new LowPolyCloudSettings
        {
            Subdivisions = 1,
            NoiseSeed = 99,
            DisplacementStrength = 0.18f,
            DisplacementNoiseScale = 25f,
            DisplacementOctaves = 2,
            BottomSmoothing = 0.25f,
            TopColor = new Color(1f, 0.96f, 0.9f),
            BottomColor = new Color(0.55f, 0.62f, 0.75f),
        };
    }
}
