using System.Collections.Generic;
using ProceduralClouds.Core.Data;
using ProceduralClouds.Core.Math;
using ProceduralClouds.Rendering.Pooling;
using UnityEngine;

namespace ProceduralClouds.Rendering.LowPoly
{
    /// <summary>Shows a simulated sky as pooled flat-shaded low poly meshes.</summary>
    public sealed class LowPolyCloudRenderer : PooledCloudRenderer
    {
        private readonly Icosphere[] spheres = new Icosphere[LowPolyCloudSettings.MaxSubdivisions + 1];
        private readonly NoiseField noise = new NoiseField(0);
        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<Color32> colors = new List<Color32>();
        private readonly List<int> triangles = new List<int>();

        private LowPolyCloudSettings settings;
        private int noiseSeed;

        public LowPolyCloudRenderer(Material material) : base(material)
        {
            settings = new LowPolyCloudSettings().Validated();
        }

        /// <summary>Sets the style for the next <c>Rebuild</c>, which must be forced if anything changed.</summary>
        public void Configure(in LowPolyCloudSettings requested)
        {
            settings = requested.Validated();
            if (settings.NoiseSeed != noiseSeed)
            {
                noiseSeed = settings.NoiseSeed;
                noise.Reseed(noiseSeed);
            }
        }

        protected override void FillMesh(Mesh mesh, in CloudData cloud, IReadOnlyList<PuffData> puffs)
        {
            var sphere = spheres[settings.Subdivisions] ??= IcosphereBuilder.Build(settings.Subdivisions);
            LowPolyCloudMeshBuilder.Build(cloud, puffs, settings, sphere, noise, vertices, colors, triangles);

            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);

            // Faces share no vertices, so this yields flat facet normals.
            mesh.RecalculateNormals();
        }
    }
}
