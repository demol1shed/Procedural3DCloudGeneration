using ProceduralClouds.Rendering.LowPoly;
using UnityEngine;

namespace ProceduralClouds.Runtime.Config
{
    /// <summary>Authorable look of the low poly clouds. Simulation settings do not belong here.</summary>
    [CreateAssetMenu(menuName = "Procedural Clouds/Low Poly Style", fileName = "LowPolyStyleProfile")]
    public sealed class LowPolyStyleProfile : ScriptableObject
    {
        [Header("Rendering")]
        [Tooltip("Material of a vertex colour cloud shader. No clouds are drawn without it.")]
        [SerializeField] private Material material = null;

        [Header("Facets")]
        [Tooltip("Icosphere detail per puff. Level 0 needs a higher bottom sink ratio to keep flat bottoms.")]
        [Range(0, 2)]
        [SerializeField] private int subdivisions = 1;

        [Tooltip("Varies the surface bumps without moving or reshaping the clusters.")]
        [SerializeField] private int noiseSeed = 99;

        [Tooltip("Largest vertex displacement, as a fraction of the puff radius.")]
        [Range(0f, 0.5f)]
        [SerializeField] private float displacementStrength = 0.18f;

        [Tooltip("World units per noise cell. Smaller values give busier surfaces.")]
        [Range(1f, 200f)]
        [SerializeField] private float displacementNoiseScale = 25f;

        [Tooltip("Layers of finer detail in the displacement noise.")]
        [Range(1, 4)]
        [SerializeField] private int displacementOctaves = 2;

        [Tooltip("Height of the rounded rim above the flat bottom, as a fraction of the puff radius.")]
        [Range(0f, 1f)]
        [SerializeField] private float bottomSmoothing = 0.25f;

        [Header("Colour")]
        [Tooltip("Face colour at the top of a cloud.")]
        [SerializeField] private Color topColor = new Color(1f, 0.96f, 0.9f);

        [Tooltip("Face colour at the condensation base.")]
        [SerializeField] private Color bottomColor = new Color(0.55f, 0.62f, 0.75f);

        public Material Material => material;

        /// <summary>Changes whenever the asset is edited in the Inspector.</summary>
        public int Revision { get; private set; }

        public LowPolyCloudSettings ToSettings() => new LowPolyCloudSettings
        {
            Subdivisions = subdivisions,
            NoiseSeed = noiseSeed,
            DisplacementStrength = displacementStrength,
            DisplacementNoiseScale = displacementNoiseScale,
            DisplacementOctaves = displacementOctaves,
            BottomSmoothing = bottomSmoothing,
            TopColor = topColor,
            BottomColor = bottomColor,
        };

        private void OnValidate()
        {
            Revision++;
#if UNITY_EDITOR
            // Editing an asset is not a scene change, so Edit Mode would not call Update on its own.
            UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
#endif
        }
    }
}
