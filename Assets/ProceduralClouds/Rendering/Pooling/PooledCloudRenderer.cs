using System;
using System.Collections.Generic;
using ProceduralClouds.Core.Data;
using ProceduralClouds.Core.Simulation;
using ProceduralClouds.Rendering.Abstractions;
using UnityEngine;

namespace ProceduralClouds.Rendering.Pooling
{
    /// <summary>
    /// Shows each cloud as one pooled mesh. Subclasses only decide what a cloud mesh looks like; the
    /// pooling, mesh reuse across wind, altitude and coverage changes, and drift sync are shared.
    /// </summary>
    public abstract class PooledCloudRenderer : ICloudStyleRenderer
    {
        private readonly CloudObjectPool pool;
        private readonly List<int> signatures = new List<int>();

        protected PooledCloudRenderer(Material material)
        {
            CloudMaterial = material;
            pool = new CloudObjectPool(material);
        }

        /// <summary>The material every cloud is drawn with. Null in tests.</summary>
        protected Material CloudMaterial { get; }

        internal CloudObjectPool Pool => pool;

        /// <summary>Meshes filled since creation.</summary>
        internal int MeshBuildCount { get; private set; }

        public void Rebuild(CloudSkySimulation sky, bool force)
        {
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

                FillMesh(slot.Mesh, sky.Clouds[i], sky.Puffs);
                slot.Signature = signatures[i];
                MeshBuildCount++;
            }
        }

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

        public virtual void Dispose() => pool.Dispose();

        /// <summary>Replaces the content of <paramref name="mesh"/> with the given cloud, relative to its position.</summary>
        protected abstract void FillMesh(Mesh mesh, in CloudData cloud, IReadOnlyList<PuffData> puffs);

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
