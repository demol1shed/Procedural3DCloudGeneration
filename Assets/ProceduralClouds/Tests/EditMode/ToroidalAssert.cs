using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace ProceduralClouds.Tests.EditMode
{
    /// <summary>Brute-force spacing check, deliberately independent of the sampler's own distance code.</summary>
    internal static class ToroidalAssert
    {
        private const float Tolerance = 0.01f;

        public static void PointsAreSeparated(IReadOnlyList<Vector2> points, Vector2 size, float minSeparation)
        {
            for (var i = 0; i < points.Count; i++)
            {
                for (var j = i + 1; j < points.Count; j++)
                {
                    Assert.That(NearestImageDistance(points[i], points[j], size),
                        Is.GreaterThanOrEqualTo(minSeparation - Tolerance), $"points {i} and {j}");
                }
            }
        }

        private static float NearestImageDistance(Vector2 a, Vector2 b, Vector2 size)
        {
            var nearest = float.MaxValue;
            for (var x = -1; x <= 1; x++)
            {
                for (var y = -1; y <= 1; y++)
                {
                    var image = b + new Vector2(x * size.x, y * size.y);
                    nearest = Mathf.Min(nearest, Vector2.Distance(a, image));
                }
            }

            return nearest;
        }
    }
}
