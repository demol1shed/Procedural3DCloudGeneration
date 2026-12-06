using System;
using ProceduralClouds.Core.Simulation;

namespace ProceduralClouds.Rendering.Abstractions
{
    /// <summary>
    /// One visual style of a simulated sky. A renderer only reads the simulation, so replacing it with
    /// another style keeps every cloud position, size and drift intact.
    /// </summary>
    public interface ICloudStyleRenderer : IDisposable
    {
        /// <summary>
        /// Matches the visuals to the sky blueprints. Pass <paramref name="force"/> when the style settings
        /// changed, as that alters every cloud. Follow with <see cref="SyncMotion"/>.
        /// </summary>
        void Rebuild(CloudSkySimulation sky, bool force);

        /// <summary>Applies the current drift and edge fade. Must not allocate.</summary>
        void SyncMotion(CloudSkySimulation sky);
    }
}
