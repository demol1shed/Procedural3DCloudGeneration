using ProceduralClouds.Rendering.Toon;
using UnityEngine;

namespace ProceduralClouds.Tests.EditMode
{
    internal static class TestToonSettings
    {
        public static ToonCloudSettings Create() => new ToonCloudSettings
        {
            Subdivisions = 2,
            BottomSmoothing = 0.25f,
            ShadowSteps = 3,
            HighlightTint = new Color(1f, 0.97f, 0.9f),
            WarmShadowColor = new Color(0.85f, 0.72f, 0.75f),
            CoolShadowColor = new Color(0.55f, 0.62f, 0.8f),
            RimColor = new Color(1f, 0.9f, 0.8f),
            RimPower = 3f,
        };
    }
}
