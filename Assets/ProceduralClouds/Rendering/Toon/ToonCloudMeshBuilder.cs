using System.Collections.Generic;
using ProceduralClouds.Core.Data;
using ProceduralClouds.Rendering.LowPoly;
using UnityEngine;

namespace ProceduralClouds.Rendering.Toon
{
    /// <summary>
    /// Turns one cloud blueprint into overlapping smooth puff spheres cut flat at the condensation base.
    /// Vertex colour red carries the height above the base, from 0 to 1, for the shader's shadow tint.
    /// </summary>
    public static class ToonCloudMeshBuilder
    {
        /// <summary>
        /// Replaces the content of the lists with the mesh of <paramref name="cloud"/>, relative to the
        /// cloud position. Expects validated settings. Allocates only if a list has to grow.
        /// </summary>
        public static void Build(in CloudData cloud, IReadOnlyList<PuffData> puffs, in ToonCloudSettings settings,
            Icosphere sphere, List<Vector3> vertices, List<Vector3> normals, List<Color32> colors,
            List<int> triangles)
        {
            vertices.Clear();
            normals.Clear();
            colors.Clear();
            triangles.Clear();

            var cloudTop = CloudShape.FindTop(cloud, puffs);
            for (var i = 0; i < cloud.PuffCount; i++)
            {
                AppendPuff(puffs[cloud.PuffStartIndex + i], settings, sphere, cloudTop, vertices, normals, colors,
                    triangles);
            }
        }

        private static void AppendPuff(in PuffData puff, in ToonCloudSettings settings, Icosphere sphere,
            float cloudTop, List<Vector3> vertices, List<Vector3> normals, List<Color32> colors,
            List<int> triangles)
        {
            var firstVertex = vertices.Count;
            var smoothingHeight = settings.BottomSmoothing * puff.Radius;
            for (var i = 0; i < sphere.Directions.Count; i++)
            {
                var direction = sphere.Directions[i];
                var point = puff.LocalOffset + direction * puff.Radius;
                var flattenedHeight = CloudShape.FlattenBottom(point.y, smoothingHeight);

                vertices.Add(new Vector3(point.x, flattenedHeight, point.z));
                normals.Add(BottomNormal(direction, point.y, smoothingHeight));

                var height = Mathf.Clamp01(flattenedHeight / cloudTop);
                colors.Add(new Color(height, 0f, 0f));
            }

            for (var i = 0; i < sphere.Triangles.Count; i++)
            {
                triangles.Add(firstVertex + sphere.Triangles[i]);
            }
        }

        // Squashed vertices would otherwise keep the sphere's sideways normals and light the flat base as
        // if it were curved. Turning them down by how far they were squashed makes the base read flat.
        private static Vector3 BottomNormal(Vector3 direction, float rawHeight, float smoothingHeight)
        {
            if (rawHeight >= smoothingHeight)
            {
                return direction;
            }

            var squash = smoothingHeight <= 0f ? 1f : 1f - Mathf.Max(rawHeight, 0f) / smoothingHeight;
            return Vector3.Slerp(direction, Vector3.down, squash * squash);
        }
    }
}
