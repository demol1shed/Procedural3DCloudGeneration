using System.Collections.Generic;
using ProceduralClouds.Core.Environment;
using ProceduralClouds.Core.Math;
using UnityEngine;

namespace ProceduralClouds.Rendering.Environment
{
    /// <summary>A conifer: a six-sided trunk under two stacked cones.</summary>
    public static class TreeMeshBuilder
    {
        private const int Sides = 6;

        // All proportions are fractions of the tree height.
        private const float TrunkRadius = 0.06f;
        private const float TrunkTop = 0.35f;

        // Buried far enough that the downhill side does not float on the slopes trees may stand on.
        private const float TrunkBottom = -0.05f;
        private const float LowerConeBase = 0.25f;
        private const float LowerConeTip = 0.75f;
        private const float LowerConeRadius = 0.28f;
        private const float UpperConeBase = 0.5f;
        private const float UpperConeTip = 1f;
        private const float UpperConeRadius = 0.2f;
        private const float MinWidthFactor = 0.8f;
        private const float MaxWidthFactor = 1.2f;

        /// <summary>Appends one tree in world space.</summary>
        public static void Append(in ScatterInstance tree, in EnvironmentPalette palette, List<Vector3> vertices,
            List<Color32> colors, List<int> triangles)
        {
            var width = new DeterministicRng(tree.VariantSeed).Range(MinWidthFactor, MaxWidthFactor);
            AppendTrunk(tree, palette.TrunkColor, vertices, colors, triangles);
            AppendCone(tree, LowerConeBase, LowerConeTip, LowerConeRadius * width, palette.FoliageColor,
                vertices, colors, triangles);
            AppendCone(tree, UpperConeBase, UpperConeTip, UpperConeRadius * width, palette.FoliageColor,
                vertices, colors, triangles);
        }

        // No end caps: the bottom is underground and the top is inside the lower cone.
        private static void AppendTrunk(in ScatterInstance tree, Color32 color, List<Vector3> vertices,
            List<Color32> colors, List<int> triangles)
        {
            for (var i = 0; i < Sides; i++)
            {
                var bottom = RingPoint(tree, i, TrunkRadius, TrunkBottom);
                var nextBottom = RingPoint(tree, i + 1, TrunkRadius, TrunkBottom);
                var top = RingPoint(tree, i, TrunkRadius, TrunkTop);
                var nextTop = RingPoint(tree, i + 1, TrunkRadius, TrunkTop);
                FlatTriangle.Append(bottom, top, nextBottom, color, vertices, colors, triangles);
                FlatTriangle.Append(nextBottom, top, nextTop, color, vertices, colors, triangles);
            }
        }

        private static void AppendCone(in ScatterInstance tree, float baseHeight, float tipHeight, float radius,
            Color32 color, List<Vector3> vertices, List<Color32> colors, List<int> triangles)
        {
            var tip = tree.Position + Vector3.up * (tipHeight * tree.Scale);
            for (var i = 0; i < Sides; i++)
            {
                FlatTriangle.Append(RingPoint(tree, i, radius, baseHeight), tip,
                    RingPoint(tree, i + 1, radius, baseHeight), color, vertices, colors, triangles);
            }

            // The underside, fanned from the first corner and wound to face down.
            var first = RingPoint(tree, 0, radius, baseHeight);
            for (var i = 1; i < Sides - 1; i++)
            {
                FlatTriangle.Append(first, RingPoint(tree, i, radius, baseHeight),
                    RingPoint(tree, i + 1, radius, baseHeight), color, vertices, colors, triangles);
            }
        }

        private static Vector3 RingPoint(in ScatterInstance tree, int corner, float radius, float height)
        {
            var angle = (tree.YawDegrees + corner % Sides * (360f / Sides)) * Mathf.Deg2Rad;
            return tree.Position +
                   new Vector3(Mathf.Cos(angle) * radius, height, Mathf.Sin(angle) * radius) * tree.Scale;
        }
    }
}
