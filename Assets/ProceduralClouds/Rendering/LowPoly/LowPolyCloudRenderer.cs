using System;
using System.Collections.Generic;
using ProceduralClouds.Core.Data;
using ProceduralClouds.Core.Math;
using ProceduralClouds.Core.Simulation;
using ProceduralClouds.Rendering.Pooling;
using UnityEngine;

namespace ProceduralClouds.Rendering.LowPoly
{
    /// <summary>Shows a simulated sky as pooled low poly meshes.</summary>
    public sealed class LowPolyCloudRenderer : IDisposable
    {
        private readonly CloudObjectPool pool;
        private readonly Icosphere[] spheres = new Icosphere[LowPolyCloudSettings.MaxSubdivisions + 1];
        private readonly NoiseField noise = new NoiseField(0);
        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<Color32> colors = new List<Color32>();
        private readonly List<int> triangles = new List<int>();
        private readonly List<int> signatures = new List<int>();

        private int noiseSeed;

        public LowPolyCloudRenderer(Material material)
        {
            pool = new CloudObjectPool(material);
        }

        internal CloudObjectPool Pool => pool;

        /// <summary>Meshes filled since creation.</summary>
        internal int MeshBuildCount { get; private set; }

        /// <summary>
        /// Matches the pool to the sky and refills the meshes whose blueprint changed. Pass
        /// <paramref name="force"/> when the settings changed, as that alters every mesh. Follow with
        /// <see cref="SyncMotion"/>, which places new clouds and makes them visible.
        /// </summary>
        public void Rebuild(CloudSkySimulation sky, in LowPolyCloudSettings requested, bool force)
        {
            var settings = requested.Validated();
            if (settings.NoiseSeed != noiseSeed)
            {
                noiseSeed = settings.NoiseSeed;
                noise.Reseed(noiseSeed);
            }

            if (force)
            {
                pool.InvalidateMeshes();
            }

            signatures.Clear();
            for (var i = 0; i < sky.Clouds.Count; i++)
            {
                signatures.Add(ComputeSignature(sky.Clouds[i], sky.Puffs));
            }

            pool.Arrange(signatures);
            for (var i = 0; i < signatures.Count; i++)
            {
                var slot = pool[i];

                // Wind, altitude and coverage leave most blueprints alone, so their meshes are reused.
                if (slot.Signature == signatures[i])
                {
                    continue;
                }

                FillMesh(slot.Mesh, sky.Clouds[i], sky.Puffs, settings);
                slot.Signature = signatures[i];
            }
        }

        /// <summary>Applies the current drift and edge fade. Allocates nothing.</summary>
        public void SyncMotion(CloudSkySimulation sky)
        {
            var count = Mathf.Min(sky.Clouds.Count, pool.ActiveCount);
            for (var i = 0; i < count; i++)
            {
                var cloud = sky.Clouds[i];
                var slot = pool[i];
                var isVisible = cloud.Fade > 0f;
                if (isVisible)
                {
                    // Scaling around the base point lets opaque clouds condense and dissolve at the border.
                    slot.Transform.position = cloud.Position;
                    slot.Transform.localScale = Vector3.one * cloud.Fade;
                }

                slot.SetVisible(isVisible);
            }
        }

        public void Dispose() => pool.Dispose();

        private void FillMesh(Mesh mesh, in CloudData cloud, IReadOnlyList<PuffData> puffs,
            in LowPolyCloudSettings settings)
        {
            var sphere = spheres[settings.Subdivisions] ??= IcosphereBuilder.Build(settings.Subdivisions);
            LowPolyCloudMeshBuilder.Build(cloud, puffs, settings, sphere, noise, vertices, colors, triangles);

            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);

            // Faces share no vertices, so this yields flat facet normals.
            mesh.RecalculateNormals();
            MeshBuildCount++;
        }

        private static int ComputeSignature(in CloudData cloud, IReadOnlyList<PuffData> puffs)
        {
            var hash = new HashCode();
            hash.Add(cloud.AnchorPosition);
            hash.Add(cloud.PuffCount);
            for (var i = 0; i < cloud.PuffCount; i++)
            {
                var puff = puffs[cloud.PuffStartIndex + i];
                hash.Add(puff.LocalOffset);
                hash.Add(puff.Radius);
            }

            return hash.ToHashCode();
        }
    }
}
