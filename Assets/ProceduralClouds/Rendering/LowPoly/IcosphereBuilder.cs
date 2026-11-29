using System.Collections.Generic;
using UnityEngine;

namespace ProceduralClouds.Rendering.LowPoly
{
    /// <summary>A unit sphere with shared vertices, used as the template of every puff.</summary>
    public sealed class Icosphere
    {
        internal Icosphere(Vector3[] directions, int[] triangles)
        {
            Directions = directions;
            Triangles = triangles;
        }

        /// <summary>Unit vectors from the centre to each vertex.</summary>
        public IReadOnlyList<Vector3> Directions { get; }

        /// <summary>Three vertex indices per face, wound to face outwards.</summary>
        public IReadOnlyList<int> Triangles { get; }
    }

    /// <summary>Builds an icosahedron and splits each face into four per subdivision. Allocates.</summary>
    public static class IcosphereBuilder
    {
        private const float GoldenRatio = 1.61803399f;

        // The corners of three orthogonal golden rectangles are the 12 icosahedron vertices.
        private static readonly Vector3[] BaseVertices =
        {
            new Vector3(-1f, GoldenRatio, 0f), new Vector3(1f, GoldenRatio, 0f),
            new Vector3(-1f, -GoldenRatio, 0f), new Vector3(1f, -GoldenRatio, 0f),
            new Vector3(0f, -1f, GoldenRatio), new Vector3(0f, 1f, GoldenRatio),
            new Vector3(0f, -1f, -GoldenRatio), new Vector3(0f, 1f, -GoldenRatio),
            new Vector3(GoldenRatio, 0f, -1f), new Vector3(GoldenRatio, 0f, 1f),
            new Vector3(-GoldenRatio, 0f, -1f), new Vector3(-GoldenRatio, 0f, 1f),
        };

        private static readonly int[] BaseTriangles =
        {
            0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11,
            1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
            3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9,
            4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1,
        };

        public static Icosphere Build(int subdivisions)
        {
            var directions = new List<Vector3>(BaseVertices.Length);
            foreach (var vertex in BaseVertices)
            {
                directions.Add(vertex.normalized);
            }

            var triangles = BaseTriangles;
            var midpoints = new Dictionary<long, int>();
            for (var level = 0; level < subdivisions; level++)
            {
                triangles = Subdivide(triangles, directions, midpoints);
            }

            return new Icosphere(directions.ToArray(), (int[])triangles.Clone());
        }

        private static int[] Subdivide(int[] triangles, List<Vector3> directions, Dictionary<long, int> midpoints)
        {
            var result = new int[triangles.Length * 4];
            var next = 0;
            for (var i = 0; i < triangles.Length; i += 3)
            {
                var a = triangles[i];
                var b = triangles[i + 1];
                var c = triangles[i + 2];
                var ab = Midpoint(a, b, directions, midpoints);
                var bc = Midpoint(b, c, directions, midpoints);
                var ca = Midpoint(c, a, directions, midpoints);

                // Three corner faces and the middle one, all keeping the parent's winding.
                foreach (var index in new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca })
                {
                    result[next++] = index;
                }
            }

            return result;
        }

        // Neighbouring faces share an edge, so the cache keeps the sphere watertight.
        private static int Midpoint(int a, int b, List<Vector3> directions, Dictionary<long, int> midpoints)
        {
            var key = ((long)Mathf.Min(a, b) << 32) | (uint)Mathf.Max(a, b);
            if (midpoints.TryGetValue(key, out var index))
            {
                return index;
            }

            index = directions.Count;
            directions.Add((directions[a] + directions[b]).normalized);
            midpoints.Add(key, index);
            return index;
        }
    }
}
