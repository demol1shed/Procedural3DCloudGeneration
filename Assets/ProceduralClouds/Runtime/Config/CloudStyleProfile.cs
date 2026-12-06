using ProceduralClouds.Rendering.Abstractions;
using UnityEngine;

namespace ProceduralClouds.Runtime.Config
{
    /// <summary>
    /// Authorable look of the clouds in one visual style. A profile creates and configures the renderer
    /// of its own style, so the controller never depends on a concrete style.
    /// </summary>
    public abstract class CloudStyleProfile : ScriptableObject
    {
        [Header("Rendering")]
        [Tooltip("Material of the style's cloud shader. No clouds are drawn without it.")]
        [SerializeField] private Material material = null;

        public Material Material => material;

        /// <summary>Changes whenever the asset is edited in the Inspector.</summary>
        public int Revision { get; private set; }

        /// <summary>Creates a renderer of this style, which the caller owns and must dispose.</summary>
        public abstract ICloudStyleRenderer CreateRenderer();

        /// <summary>
        /// Applies this profile to a renderer from <see cref="CreateRenderer"/>. Follow with a forced
        /// <see cref="ICloudStyleRenderer.Rebuild"/>.
        /// </summary>
        public abstract void Configure(ICloudStyleRenderer renderer);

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
