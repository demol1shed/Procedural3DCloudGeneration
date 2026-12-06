using UnityEngine;

namespace ProceduralClouds.Rendering.Toon
{
    /// <summary>Plain input of the toon style. Renderers and builders expect a validated copy.</summary>
    public struct ToonCloudSettings
    {
        // Shared vertices keep a 10-puff cloud at 6420 vertices, far inside the 16-bit mesh index range.
        internal const int MaxSubdivisions = 3;
        internal const int MaxShadowSteps = 6;
        private const float MinRimPower = 0.1f;

        public int Subdivisions;

        /// <summary>Height of the rounded rim above the flat bottom, as a fraction of the puff radius.</summary>
        public float BottomSmoothing;

        /// <summary>Number of light bands between full shadow and full highlight.</summary>
        public int ShadowSteps;

        public Color HighlightTint;
        public Color WarmShadowColor;
        public Color CoolShadowColor;
        public Color RimColor;

        /// <summary>Higher values squeeze the rim light towards the silhouette.</summary>
        public float RimPower;

        /// <summary>Returns a copy with every value clamped to a range the builder and shader can handle.</summary>
        public ToonCloudSettings Validated()
        {
            var result = this;
            result.Subdivisions = Mathf.Clamp(Subdivisions, 0, MaxSubdivisions);
            result.BottomSmoothing = Mathf.Clamp01(BottomSmoothing);
            result.ShadowSteps = Mathf.Clamp(ShadowSteps, 1, MaxShadowSteps);
            result.RimPower = Mathf.Max(RimPower, MinRimPower);
            return result;
        }
    }
}
