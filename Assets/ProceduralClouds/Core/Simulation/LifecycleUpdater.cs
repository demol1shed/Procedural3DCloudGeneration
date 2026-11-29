using UnityEngine;

namespace ProceduralClouds.Core.Simulation
{
    /// <summary>Boundary recycling and edge fading of drifting clouds.</summary>
    public static class LifecycleUpdater
    {
        /// <summary>Wraps a horizontal position into [0, size].</summary>
        public static Vector2 WrapPosition(Vector2 position, Vector2 size) =>
            new Vector2(Mathf.Repeat(position.x, size.x), Mathf.Repeat(position.y, size.y));

        /// <summary>
        /// Smoothstep from 0 on the border to 1 at <paramref name="fadeWidth"/> inside it. A cloud is
        /// therefore invisible at the moment it wraps. <paramref name="fadeWidth"/> must be positive.
        /// </summary>
        public static float ComputeEdgeFade(Vector2 position, Vector2 size, float fadeWidth)
        {
            // Nested two-argument calls: the three-or-more overload of Mathf.Min allocates an array.
            var edgeDistance = Mathf.Min(
                Mathf.Min(position.x, size.x - position.x),
                Mathf.Min(position.y, size.y - position.y));
            var t = Mathf.Clamp01(edgeDistance / fadeWidth);
            return t * t * (3f - 2f * t);
        }
    }
}
