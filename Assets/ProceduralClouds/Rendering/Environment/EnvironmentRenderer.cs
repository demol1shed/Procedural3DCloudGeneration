using System;
using System.Collections.Generic;
using ProceduralClouds.Core.Environment;
using ProceduralClouds.Rendering.LowPoly;
using UnityEngine;
using UnityEngine.Rendering;

namespace ProceduralClouds.Rendering.Environment
{
    /// <summary>Shows an environment layout as one mesh on a hidden object that is never saved.</summary>
    public sealed class EnvironmentRenderer : IDisposable
    {
        internal const string ObjectName = "Environment";
        internal const string MeshName = "Environment Mesh";

        private readonly Icosphere rockTemplate = IcosphereBuilder.Build(0);
        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<Color32> colors = new List<Color32>();
        private readonly List<int> triangles = new List<int>();
        private readonly GameObject gameObject;

        public EnvironmentRenderer(Material material)
        {
            // A full terrain with its trees exceeds the 65535 vertices of 16-bit indices.
            Mesh = new Mesh { name = MeshName, hideFlags = HideFlags.DontSave, indexFormat = IndexFormat.UInt32 };

            // A root object for the same reason as the pooled clouds: it is released while its owner deactivates.
            gameObject = new GameObject(ObjectName) { hideFlags = HideFlags.HideAndDontSave };
            gameObject.AddComponent<MeshFilter>().sharedMesh = Mesh;
            gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        internal Mesh Mesh { get; }

        /// <summary>Refills the mesh from the layout.</summary>
        public void Rebuild(EnvironmentLayout layout, in EnvironmentPalette palette)
        {
            vertices.Clear();
            colors.Clear();
            triangles.Clear();

            TerrainMeshBuilder.Append(layout.Terrain, palette, vertices, colors, triangles);
            for (var i = 0; i < layout.Trees.Count; i++)
            {
                TreeMeshBuilder.Append(layout.Trees[i], palette, vertices, colors, triangles);
            }

            for (var i = 0; i < layout.Rocks.Count; i++)
            {
                var rock = layout.Rocks[i];
                layout.Terrain.SampleSurface(rock.Position.x, rock.Position.z, out _, out var normal);
                RockMeshBuilder.Append(rock, normal, rockTemplate, palette, vertices, colors, triangles);
            }

            Mesh.Clear();
            Mesh.SetVertices(vertices);
            Mesh.SetColors(colors);
            Mesh.SetTriangles(triangles, 0);

            // Faces share no vertices, so this yields flat facet normals.
            Mesh.RecalculateNormals();
        }

        public void Dispose()
        {
            ProceduralResource.Release(gameObject);
            ProceduralResource.Release(Mesh);
        }
    }
}
