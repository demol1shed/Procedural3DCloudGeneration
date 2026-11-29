using UnityEngine;

namespace ProceduralClouds.Rendering.LowPoly
{
    /// <summary>Plain input of the low poly style. The mesh builder expects a validated copy.</summary>
    public struct LowPolyCloudSettings
    {
        // Two levels keep a 32-puff cloud at 30720 vertices, inside the 16-bit mesh index range.
        internal const int MaxSubdivisions = 2;
        private const float MaxDisplacementStrength = 0.5f;
        private const float MinNoiseScale = 0.1f;
        private const int MaxDisplacementOctaves = 4;

        public int Subdivisions;
        public int NoiseSeed;

        /// <summary>Largest vertex displacement, as a fraction of the puff radius.</summary>
        public float DisplacementStrength;

        /// <summary>World units per noise cell.</summary>
        public float DisplacementNoiseScale;

        public int DisplacementOctaves;

        /// <summary>Height of the rounded rim above the flat bottom, as a fraction of the puff radius.</summary>
        public float BottomSmoothing;

        public Color TopColor;
        public Color BottomColor;

        /// <summary>Returns a copy with every value clamped to a range the mesh builder can handle.</summary>
        public LowPolyCloudSettings Validated()
        {
            var result = this;
            result.Subdivisions = Mathf.Clamp(Subdivisions, 0, MaxSubdivisions);
            result.DisplacementStrength = Mathf.Clamp(DisplacementStrength, 0f, MaxDisplacementStrength);
            result.DisplacementNoiseScale = Mathf.Max(DisplacementNoiseScale, MinNoiseScale);
            result.DisplacementOctaves = Mathf.Clamp(DisplacementOctaves, 1, MaxDisplacementOctaves);
            result.BottomSmoothing = Mathf.Clamp01(BottomSmoothing);
            return result;
        }
    }
}
