using ProceduralClouds.Core.Environment;
using ProceduralClouds.Rendering.Environment;
using UnityEngine;

namespace ProceduralClouds.Runtime.Config
{
    /// <summary>Authorable layout and look of the ground under the sky.</summary>
    [CreateAssetMenu(menuName = "Procedural Clouds/Environment", fileName = "EnvironmentProfile")]
    public sealed class EnvironmentProfile : ScriptableObject
    {
        [Header("Rendering")]
        [Tooltip("Material of a vertex colour shader. Nothing is drawn without it.")]
        [SerializeField] private Material material = null;

        [Header("Determinism")]
        [Tooltip("The same seed and settings always give the same environment.")]
        [SerializeField] private int seed = 1;

        [Header("Terrain")]
        [Tooltip("Side length of the square terrain, centred on the world origin.")]
        [Range(500f, 6000f)]
        [SerializeField] private float size = 3200f;

        [Tooltip("Terrain cells per side. Fewer cells give larger facets.")]
        [Range(8, 256)]
        [SerializeField] private int gridResolution = 120;

        [Tooltip("Largest height of the plains.")]
        [Range(0f, 40f)]
        [SerializeField] private float plainsHeight = 15f;

        [Header("Mountains")]
        [Tooltip("Distance from the origin at which the mountains start to rise.")]
        [Range(0f, 2500f)]
        [SerializeField] private float valleyRadius = 1000f;

        [Tooltip("Distance over which the mountains reach their full height.")]
        [Range(1f, 1000f)]
        [SerializeField] private float mountainFalloff = 300f;

        [Tooltip("Largest height the mountains add to the plains.")]
        [Range(0f, 800f)]
        [SerializeField] private float mountainHeight = 350f;

        [Tooltip("Mountain noise cells across the terrain. Fewer cells give broader mountains.")]
        [Range(1, 32)]
        [SerializeField] private int mountainNoiseCells = 6;

        [Tooltip("Higher values give narrower crests and wider passes.")]
        [Range(0.5f, 6f)]
        [SerializeField] private float mountainSharpness = 2f;

        [Header("Trees")]
        [Tooltip("Minimum horizontal distance between trees.")]
        [Range(10f, 100f)]
        [SerializeField] private float treeMinSeparation = 20f;

        [Tooltip("Higher values grow larger forests.")]
        [Range(0f, 1f)]
        [SerializeField] private float forestCoverage = 0.45f;

        [Tooltip("No trees grow at or above this height.")]
        [Range(0f, 800f)]
        [SerializeField] private float treeLineHeight = 150f;

        [Tooltip("No trees grow on steeper ground.")]
        [Range(0f, 90f)]
        [SerializeField] private float treeMaxSlopeDegrees = 30f;

        [Range(1f, 50f)]
        [SerializeField] private float treeHeightMin = 8f;

        [Range(1f, 50f)]
        [SerializeField] private float treeHeightMax = 16f;

        [Tooltip("Upper limit on the number of trees.")]
        [Range(0, 10000)]
        [SerializeField] private int maxTreeCount = 2000;

        [Header("Rocks")]
        [Tooltip("Minimum horizontal distance between possible rock spots.")]
        [Range(20f, 300f)]
        [SerializeField] private float rockMinSeparation = 60f;

        [Tooltip("Share of the spots that get a rock.")]
        [Range(0f, 1f)]
        [SerializeField] private float rockChance = 0.3f;

        [Tooltip("Smallest rock radius.")]
        [Range(0.5f, 40f)]
        [SerializeField] private float rockSizeMin = 3f;

        [Tooltip("Largest rock radius.")]
        [Range(0.5f, 40f)]
        [SerializeField] private float rockSizeMax = 10f;

        [Tooltip("Upper limit on the number of rocks.")]
        [Range(0, 2000)]
        [SerializeField] private int maxRockCount = 300;

        [Header("Colour")]
        [SerializeField] private Color grassColor = new Color(0.45f, 0.62f, 0.3f);

        [Tooltip("Terrain steeper than the cliff slope.")]
        [SerializeField] private Color cliffColor = new Color(0.5f, 0.46f, 0.42f);

        [Range(0f, 90f)]
        [SerializeField] private float cliffSlopeDegrees = 35f;

        [SerializeField] private Color foliageColor = new Color(0.2f, 0.42f, 0.24f);

        [SerializeField] private Color trunkColor = new Color(0.4f, 0.28f, 0.18f);

        [SerializeField] private Color rockColor = new Color(0.55f, 0.54f, 0.52f);

        public Material Material => material;

        /// <summary>Changes whenever the asset is edited in the Inspector.</summary>
        public int Revision { get; private set; }

        public EnvironmentSettings ToSettings() => new EnvironmentSettings
        {
            Seed = seed,
            Size = size,
            GridResolution = gridResolution,
            PlainsHeight = plainsHeight,
            ValleyRadius = valleyRadius,
            MountainFalloff = mountainFalloff,
            MountainHeight = mountainHeight,
            MountainNoiseCells = mountainNoiseCells,
            MountainSharpness = mountainSharpness,
            TreeMinSeparation = treeMinSeparation,
            ForestCoverage = forestCoverage,
            TreeLineHeight = treeLineHeight,
            TreeMaxSlopeDegrees = treeMaxSlopeDegrees,
            TreeHeightMin = treeHeightMin,
            TreeHeightMax = treeHeightMax,
            MaxTreeCount = maxTreeCount,
            RockMinSeparation = rockMinSeparation,
            RockChance = rockChance,
            RockSizeMin = rockSizeMin,
            RockSizeMax = rockSizeMax,
            MaxRockCount = maxRockCount,
        };

        public EnvironmentPalette ToPalette() => new EnvironmentPalette
        {
            GrassColor = grassColor,
            CliffColor = cliffColor,
            CliffSlopeDegrees = cliffSlopeDegrees,
            FoliageColor = foliageColor,
            TrunkColor = trunkColor,
            RockColor = rockColor,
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
