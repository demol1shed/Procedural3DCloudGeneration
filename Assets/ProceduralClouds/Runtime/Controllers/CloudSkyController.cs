using ProceduralClouds.Core.Simulation;
using ProceduralClouds.Rendering.LowPoly;
using ProceduralClouds.Runtime.Config;
using UnityEngine;

namespace ProceduralClouds.Runtime.Controllers
{
    /// <summary>Owns the scene's sky simulation, shows it in the chosen style and advances it in Play Mode.</summary>
    [ExecuteAlways]
    public sealed class CloudSkyController : MonoBehaviour
    {
        [Tooltip("Settings of the simulated sky.")]
        [SerializeField] private CloudSkyConfig config = null;

        [Tooltip("Look of the clouds. Nothing is rendered while unassigned.")]
        [SerializeField] private LowPolyStyleProfile style = null;

        private CloudSkySimulation simulation;
        private int builtRevision;
        private int skyVersion;
        private bool isDirty;

        private LowPolyCloudRenderer cloudRenderer;
        private LowPolyStyleProfile renderedStyle;
        private Material renderedMaterial;
        private int renderedStyleRevision;
        private int renderedSkyVersion;

        /// <summary>The up-to-date sky, built on first access. Null while no config is assigned.</summary>
        public CloudSkySimulation Simulation
        {
            get
            {
                if (config == null)
                {
                    return null;
                }

                if (simulation == null)
                {
                    simulation = new CloudSkySimulation(config.ToSettings());
                }
                else if (isDirty || builtRevision != config.Revision)
                {
                    simulation.Generate(config.ToSettings());
                }
                else
                {
                    return simulation;
                }

                isDirty = false;
                builtRevision = config.Revision;

                // The gizmo also reads this property, so the renderer cannot rely on seeing the dirty flag.
                skyVersion++;
                return simulation;
            }
        }

        private void OnEnable() => Render(Simulation);

        private void OnDisable() => ReleaseRenderer();

        private void OnValidate() => isDirty = true;

        private void Update()
        {
            var sky = Simulation;
            if (Application.isPlaying)
            {
                sky?.Tick(Time.deltaTime);
            }

            Render(sky);
        }

        private void Render(CloudSkySimulation sky)
        {
            if (sky == null || style == null || style.Material == null)
            {
                ReleaseRenderer();
                return;
            }

            if (renderedMaterial != style.Material)
            {
                ReleaseRenderer();
            }

            var isStyleChanged = cloudRenderer == null || renderedStyle != style ||
                                 renderedStyleRevision != style.Revision;
            if (cloudRenderer == null)
            {
                renderedMaterial = style.Material;
                cloudRenderer = new LowPolyCloudRenderer(renderedMaterial);
            }

            if (isStyleChanged || renderedSkyVersion != skyVersion)
            {
                cloudRenderer.Rebuild(sky, style.ToSettings(), isStyleChanged);
                renderedStyle = style;
                renderedStyleRevision = style.Revision;
                renderedSkyVersion = skyVersion;
            }

            cloudRenderer.SyncMotion(sky);
        }

        private void ReleaseRenderer()
        {
            cloudRenderer?.Dispose();
            cloudRenderer = null;
        }
    }
}
