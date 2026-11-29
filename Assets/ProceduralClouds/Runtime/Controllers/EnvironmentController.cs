using ProceduralClouds.Core.Environment;
using ProceduralClouds.Rendering.Environment;
using ProceduralClouds.Runtime.Config;
using UnityEngine;

namespace ProceduralClouds.Runtime.Controllers
{
    /// <summary>Shows the environment of a profile and regenerates it only when the profile changes.</summary>
    [ExecuteAlways]
    public sealed class EnvironmentController : MonoBehaviour
    {
        [Tooltip("Layout and look of the ground. Nothing is rendered while unassigned.")]
        [SerializeField] private EnvironmentProfile profile = null;

        private readonly EnvironmentLayout layout = new EnvironmentLayout();

        private EnvironmentRenderer environmentRenderer;
        private EnvironmentProfile builtProfile;
        private Material builtMaterial;
        private int builtRevision;

        private void OnEnable() => Refresh();

        private void OnDisable() => ReleaseRenderer();

        private void Update() => Refresh();

        private void Refresh()
        {
            if (profile == null || profile.Material == null)
            {
                ReleaseRenderer();
                return;
            }

            if (builtMaterial != profile.Material)
            {
                ReleaseRenderer();
            }

            if (environmentRenderer != null && builtProfile == profile && builtRevision == profile.Revision)
            {
                return;
            }

            builtMaterial = profile.Material;
            builtProfile = profile;
            builtRevision = profile.Revision;
            environmentRenderer ??= new EnvironmentRenderer(builtMaterial);
            layout.Generate(profile.ToSettings());
            environmentRenderer.Rebuild(layout, profile.ToPalette());
        }

        private void ReleaseRenderer()
        {
            environmentRenderer?.Dispose();
            environmentRenderer = null;
        }
    }
}
