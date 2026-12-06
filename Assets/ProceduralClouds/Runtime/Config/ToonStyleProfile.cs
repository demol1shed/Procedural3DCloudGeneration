using ProceduralClouds.Rendering.Abstractions;
using ProceduralClouds.Rendering.Toon;
using UnityEngine;

namespace ProceduralClouds.Runtime.Config
{
    /// <summary>Authorable look of the toon clouds. Simulation settings do not belong here.</summary>
    [CreateAssetMenu(menuName = "Procedural Clouds/Toon Style", fileName = "ToonStyleProfile")]
    public sealed class ToonStyleProfile : CloudStyleProfile
    {
        [Header("Shape")]
        [Tooltip("Icosphere detail per puff. Higher values give rounder puffs and more vertices.")]
        [Range(0, ToonCloudSettings.MaxSubdivisions)]
        [SerializeField] private int subdivisions = 2;

        [Tooltip("Height of the rounded rim above the flat bottom, as a fraction of the puff radius.")]
        [Range(0f, 1f)]
        [SerializeField] private float bottomSmoothing = 0.25f;

        [Header("Shading")]
        [Tooltip("Number of light bands between full shadow and full highlight.")]
        [Range(1, ToonCloudSettings.MaxShadowSteps)]
        [SerializeField] private int shadowSteps = 3;

        [Tooltip("Colour of the fully lit band.")]
        [SerializeField] private Color highlightTint = new Color(1f, 0.97f, 0.9f);

        [Tooltip("Shadow colour towards the top of a cloud.")]
        [SerializeField] private Color warmShadowColor = new Color(0.72f, 0.58f, 0.66f);

        [Tooltip("Shadow colour towards the condensation base.")]
        [SerializeField] private Color coolShadowColor = new Color(0.42f, 0.5f, 0.7f);

        [Header("Rim Light")]
        [Tooltip("Colour of the hard rim along the silhouette.")]
        [SerializeField] private Color rimColor = new Color(1f, 0.9f, 0.8f);

        [Tooltip("Higher values squeeze the rim towards the silhouette.")]
        [Range(0.1f, 8f)]
        [SerializeField] private float rimPower = 3f;

        public override ICloudStyleRenderer CreateRenderer() => new ToonCloudRenderer(Material);

        public override void Configure(ICloudStyleRenderer renderer) =>
            // The controller only passes renderers this profile created.
            ((ToonCloudRenderer)renderer).Configure(ToSettings());

        public ToonCloudSettings ToSettings() => new ToonCloudSettings
        {
            Subdivisions = subdivisions,
            BottomSmoothing = bottomSmoothing,
            ShadowSteps = shadowSteps,
            HighlightTint = highlightTint,
            WarmShadowColor = warmShadowColor,
            CoolShadowColor = coolShadowColor,
            RimColor = rimColor,
            RimPower = rimPower,
        };
    }
}
