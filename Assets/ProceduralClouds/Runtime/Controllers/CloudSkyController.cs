using ProceduralClouds.Core.Simulation;
using ProceduralClouds.Runtime.Config;
using UnityEngine;

namespace ProceduralClouds.Runtime.Controllers
{
    /// <summary>Owns the scene's sky simulation and advances it in Play Mode.</summary>
    public sealed class CloudSkyController : MonoBehaviour
    {
        [Tooltip("Settings of the simulated sky.")]
        [SerializeField] private CloudSkyConfig config = null;

        private CloudSkySimulation simulation;
        private int builtRevision;
        private bool isDirty;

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
                return simulation;
            }
        }

        private void OnValidate() => isDirty = true;

        private void Update() => Simulation?.Tick(Time.deltaTime);
    }
}
