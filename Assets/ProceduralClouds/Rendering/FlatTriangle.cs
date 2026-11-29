using System.Collections.Generic;
using UnityEngine;

namespace ProceduralClouds.Rendering
{
    /// <summary>Appends flat-shaded, single-colour triangles to mesh lists.</summary>
    internal static class FlatTriangle
    {
        // Every face gets its own three vertices, so recalculated normals stay flat.
        public static void Append(Vector3 a, Vector3 b, Vector3 c, Color32 color, List<Vector3> vertices,
            List<Color32> colors, List<int> triangles)
        {
            AppendVertex(a, color, vertices, colors, triangles);
            AppendVertex(b, color, vertices, colors, triangles);
            AppendVertex(c, color, vertices, colors, triangles);
        }

        private static void AppendVertex(Vector3 position, Color32 color, List<Vector3> vertices,
            List<Color32> colors, List<int> triangles)
        {
            triangles.Add(vertices.Count);
            vertices.Add(position);
            colors.Add(color);
        }
    }
}
