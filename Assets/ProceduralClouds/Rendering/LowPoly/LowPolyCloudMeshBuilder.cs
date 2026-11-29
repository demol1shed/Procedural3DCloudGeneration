using System;
using System.Collections.Generic;
using ProceduralClouds.Core.Data;
using ProceduralClouds.Core.Math;
using UnityEngine;

namespace ProceduralClouds.Rendering.LowPoly
{
    /// <summary>
    /// Turns one cloud blueprint into flat-shaded triangles: noise-displaced puff spheres, cut flat at
    /// the condensation base, with one colour per face.
    /// </summary>
    public static class LowPolyCloudMeshBuilder
    {
        // NoiseField repeats every 256 cells, its table size, so displacement does not tile visibly.
        private const int NoisePeriod = 256;

        /// <summary>
        /// Replaces the content of the three lists with the mesh of <paramref name="cloud"/>, relative to
        /// the cloud position. Expects validated settings. Allocates only if a list has to grow.
        /// </summary>
        public static void Build(in CloudData cloud, IReadOnlyList<PuffData> puffs, in LowPolyCloudSettings settings,
            Icosphere sphere, NoiseField noise, List<Vector3> vertices, List<Color32> colors, List<int> triangles)
        {
            vertices.Clear();
            colors.Clear();
            triangles.Clear();

            var cloudTop = FindTop(cloud, puffs);
            Span<Vector3> shell = stackalloc Vector3[sphere.Directions.Count];
            for (var i = 0; i < cloud.PuffCount; i++)
            {
                // Displacing the shared template vertices keeps faces connected and samples noise once each.
                ShapePuff(puffs[cloud.PuffStartIndex + i], cloud.AnchorPosition, settings, sphere, noise, shell);
                AppendSplitFaces(shell, sphere.Triangles, cloudTop, settings, vertices, colors, triangles);
            }
        }

        private static float FindTop(in CloudData cloud, IReadOnlyList<PuffData> puffs)
        {
            var top = 0f;
            for (var i = 0; i < cloud.PuffCount; i++)
            {
                var puff = puffs[cloud.PuffStartIndex + i];
                top = Mathf.Max(top, puff.LocalOffset.y + puff.Radius);
            }

            return top;
        }

        private static void ShapePuff(in PuffData puff, Vector2 anchor, in LowPolyCloudSettings settings,
            Icosphere sphere, NoiseField noise, Span<Vector3> shell)
        {
            var amplitude = settings.DisplacementStrength * puff.Radius;
            var smoothingHeight = settings.BottomSmoothing * puff.Radius;
            for (var i = 0; i < shell.Length; i++)
            {
                var direction = sphere.Directions[i];
                var point = puff.LocalOffset + direction * puff.Radius;

                // Sampling in anchor space lets overlapping puffs bulge together, and drift keeps the shape.
                var sample = new Vector3(anchor.x + point.x, point.y, anchor.y + point.z) /
                             settings.DisplacementNoiseScale;
                var density = noise.Fbm(sample.x, sample.y, sample.z, NoisePeriod, NoisePeriod,
                    settings.DisplacementOctaves);

                // Remaps [0, 1] to [-1, 1] so puffs both swell and dent.
                point += direction * ((density * 2f - 1f) * amplitude);
                point.y = FlattenBottom(point.y, smoothingHeight);
                shell[i] = point;
            }
        }

        // Exactly 0 below the base. The cubic leaves 0 with no slope and meets y = x at the smoothing
        // height with slope 1, rounding the rim without lifting any part of the flat bottom.
        private static float FlattenBottom(float height, float smoothingHeight)
        {
            if (height <= 0f)
            {
                return 0f;
            }

            if (height >= smoothingHeight)
            {
                return height;
            }

            var t = height / smoothingHeight;
            return height * t * (2f - t);
        }

        // Every face gets its own three vertices, so recalculated normals stay flat.
        private static void AppendSplitFaces(ReadOnlySpan<Vector3> shell, IReadOnlyList<int> faces, float cloudTop,
            in LowPolyCloudSettings settings, List<Vector3> vertices, List<Color32> colors, List<int> triangles)
        {
            for (var i = 0; i < faces.Count; i += 3)
            {
                var a = shell[faces[i]];
                var b = shell[faces[i + 1]];
                var c = shell[faces[i + 2]];
                var height = (a.y + b.y + c.y) / 3f;
                Color32 color = Color.Lerp(settings.BottomColor, settings.TopColor, height / cloudTop);

                AppendVertex(a, color, vertices, colors, triangles);
                AppendVertex(b, color, vertices, colors, triangles);
                AppendVertex(c, color, vertices, colors, triangles);
            }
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
