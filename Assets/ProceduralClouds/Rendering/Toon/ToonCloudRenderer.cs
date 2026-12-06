using System.Collections.Generic;
using ProceduralClouds.Core.Data;
using ProceduralClouds.Rendering.LowPoly;
using ProceduralClouds.Rendering.Pooling;
using UnityEngine;

namespace ProceduralClouds.Rendering.Toon
{
    /// <summary>Shows a simulated sky as pooled smooth puff meshes with stepped cel shading.</summary>
    public sealed class ToonCloudRenderer : PooledCloudRenderer
    {
        private static readonly int ShadowStepsId = Shader.PropertyToID("_ShadowSteps");
        private static readonly int HighlightTintId = Shader.PropertyToID("_HighlightTint");
        private static readonly int WarmShadowColorId = Shader.PropertyToID("_WarmShadowColor");
        private static readonly int CoolShadowColorId = Shader.PropertyToID("_CoolShadowColor");
        private static readonly int RimColorId = Shader.PropertyToID("_RimColor");
        private static readonly int RimPowerId = Shader.PropertyToID("_RimPower");

        private readonly Icosphere[] spheres = new Icosphere[ToonCloudSettings.MaxSubdivisions + 1];
        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<Vector3> normals = new List<Vector3>();
        private readonly List<Color32> colors = new List<Color32>();
        private readonly List<int> triangles = new List<int>();

        private ToonCloudSettings settings;

        /// <param name="source">Template material; null shows nothing, which tests rely on.</param>
        public ToonCloudRenderer(Material source) : base(CreateInstance(source))
        {
            settings = new ToonCloudSettings().Validated();
        }

        /// <summary>Sets the style for the next <c>Rebuild</c>, which must be forced if anything changed.</summary>
        public void Configure(in ToonCloudSettings requested)
        {
            settings = requested.Validated();
            if (CloudMaterial == null)
            {
                return;
            }

            CloudMaterial.SetInt(ShadowStepsId, settings.ShadowSteps);
            CloudMaterial.SetColor(HighlightTintId, settings.HighlightTint);
            CloudMaterial.SetColor(WarmShadowColorId, settings.WarmShadowColor);
            CloudMaterial.SetColor(CoolShadowColorId, settings.CoolShadowColor);
            CloudMaterial.SetColor(RimColorId, settings.RimColor);
            CloudMaterial.SetFloat(RimPowerId, settings.RimPower);
        }

        public override void Dispose()
        {
            base.Dispose();
            if (CloudMaterial != null)
            {
                ProceduralResource.Release(CloudMaterial);
            }
        }

        protected override void FillMesh(Mesh mesh, in CloudData cloud, IReadOnlyList<PuffData> puffs)
        {
            var sphere = spheres[settings.Subdivisions] ??= IcosphereBuilder.Build(settings.Subdivisions);
            ToonCloudMeshBuilder.Build(cloud, puffs, settings, sphere, vertices, normals, colors, triangles);

            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
        }

        // The pool and the shading values share one runtime copy, so the template asset is never edited.
        private static Material CreateInstance(Material source)
        {
            if (source == null)
            {
                return null;
            }

            return new Material(source) { name = source.name + " (Toon instance)", hideFlags = HideFlags.DontSave };
        }
    }
}
