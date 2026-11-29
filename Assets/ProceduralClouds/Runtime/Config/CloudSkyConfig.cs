using ProceduralClouds.Core.Data;
using UnityEngine;

namespace ProceduralClouds.Runtime.Config
{
    /// <summary>Authorable settings of one sky. Visual style settings do not belong here.</summary>
    [CreateAssetMenu(menuName = "Procedural Clouds/Sky Config", fileName = "CloudSkyConfig")]
    public sealed class CloudSkyConfig : ScriptableObject
    {
        [Header("Determinism")]
        [Tooltip("The same seed and settings always give the same sky.")]
        [SerializeField] private int seed = 1234;

        [Header("Sky Bounds")]
        [Tooltip("Width, height and depth of the sky box, centred on the world origin.")]
        [SerializeField] private Vector3 boundsSize = new Vector3(1000f, 150f, 1000f);

        [Tooltip("World height of the flat cloud bottoms.")]
        [SerializeField] private float condensationBaseAltitude = 120f;

        [Tooltip("Distance from the border over which clouds fade in and out.")]
        [Range(1f, 400f)]
        [SerializeField] private float edgeFadeWidth = 100f;

        [Header("Placement")]
        [Tooltip("Minimum horizontal distance between cloud centres.")]
        [Range(20f, 400f)]
        [SerializeField] private float minSeparation = 110f;

        [Tooltip("Higher values fill more of the sky.")]
        [Range(0f, 1f)]
        [SerializeField] private float coverage = 0.55f;

        [Tooltip("Density noise cells across the sky width. Fewer cells give larger cloud bands.")]
        [Range(1, 12)]
        [SerializeField] private int noiseCells = 3;

        [Tooltip("Layers of finer detail in the density noise.")]
        [Range(1, 6)]
        [SerializeField] private int noiseOctaves = 3;

        [Tooltip("Upper limit on the number of clouds.")]
        [Range(0, 512)]
        [SerializeField] private int maxCloudCount = 64;

        [Header("Cluster Shape")]
        [Range(5, 10)]
        [SerializeField] private int puffCountMin = 5;

        [Range(5, 10)]
        [SerializeField] private int puffCountMax = 10;

        [Tooltip("Radius of the outer puffs. Kept at least 30% of the maximum so clusters stay connected.")]
        [Range(1f, 100f)]
        [SerializeField] private float puffRadiusMin = 12f;

        [Tooltip("Radius of the core puff.")]
        [Range(1f, 100f)]
        [SerializeField] private float puffRadiusMax = 28f;

        [Tooltip("How far outer puffs sit from the core, relative to the core radius.")]
        [Range(0f, 1f)]
        [SerializeField] private float clusterSpread = 0.8f;

        [Tooltip("Fraction of each puff radius that dips below the condensation base.")]
        [Range(0f, 0.9f)]
        [SerializeField] private float bottomSinkRatio = 0.3f;

        [Header("Wind")]
        [Tooltip("Direction the wind blows towards: 0 is +Z, 90 is +X.")]
        [Range(0f, 360f)]
        [SerializeField] private float windHeadingDegrees = 60f;

        [Tooltip("World units per second.")]
        [Range(0f, 60f)]
        [SerializeField] private float windSpeed = 8f;

        /// <summary>Changes whenever the asset is edited in the Inspector.</summary>
        public int Revision { get; private set; }

        public CloudSkySettings ToSettings() => new CloudSkySettings
        {
            Seed = seed,
            BoundsSize = boundsSize,
            CondensationBaseAltitude = condensationBaseAltitude,
            EdgeFadeWidth = edgeFadeWidth,
            MinSeparation = minSeparation,
            Coverage = coverage,
            NoiseCells = noiseCells,
            NoiseOctaves = noiseOctaves,
            MaxCloudCount = maxCloudCount,
            PuffCountMin = puffCountMin,
            PuffCountMax = puffCountMax,
            PuffRadiusMin = puffRadiusMin,
            PuffRadiusMax = puffRadiusMax,
            ClusterSpread = clusterSpread,
            BottomSinkRatio = bottomSinkRatio,
            WindHeadingDegrees = windHeadingDegrees,
            WindSpeed = windSpeed,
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
