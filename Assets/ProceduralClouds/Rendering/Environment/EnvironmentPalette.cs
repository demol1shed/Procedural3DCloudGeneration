using UnityEngine;

namespace ProceduralClouds.Rendering.Environment
{
    /// <summary>Colours of the environment, as authored (sRGB).</summary>
    public struct EnvironmentPalette
    {
        public Color GrassColor;

        /// <summary>Terrain faces steeper than <see cref="CliffSlopeDegrees"/>.</summary>
        public Color CliffColor;

        public float CliffSlopeDegrees;
        public Color FoliageColor;
        public Color TrunkColor;
        public Color RockColor;
    }
}
