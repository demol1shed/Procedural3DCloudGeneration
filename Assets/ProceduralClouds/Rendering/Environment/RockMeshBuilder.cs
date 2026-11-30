using System;
using System.Collections.Generic;
using ProceduralClouds.Core.Environment;
using ProceduralClouds.Core.Math;
using ProceduralClouds.Rendering.LowPoly;
using UnityEngine;

namespace ProceduralClouds.Rendering.Environment
{
    /// <summary>A boulder: a jittered, flattened icosahedron lying along the slope, partly buried.</summary>
    public static class RockMeshBuilder
    {
        private const float MinRadiusFactor = 0.7f;
        private const float MaxRadiusFactor = 1.2f;
        private const float Flattening = 0.6f;

        // Height of the centre above the ground, as a fraction of the radius.
        private const float CentreLift = 0.15f;

        /// <summary>Appends one rock in world space. <paramref name="sphere"/> is the shared template.</summary>
        public static void Append(in ScatterInstance rock, Vector3 groundNormal, Icosphere sphere,
            in EnvironmentPalette palette, List<Vector3> vertices, List<Color32> colors, List<int> triangles)
        {
            var rng = new DeterministicRng(rock.VariantSeed);
            var rotation = Quaternion.FromToRotation(Vector3.up, groundNormal) *
                           Quaternion.Euler(0f, rock.YawDegrees, 0f);
            var centre = rock.Position + groundNormal * (CentreLift * rock.Scale);

            Span<Vector3> shell = stackalloc Vector3[sphere.Directions.Count];
            for (var i = 0; i < shell.Length; i++)
            {
                var point = sphere.Directions[i] * (rng.Range(MinRadiusFactor, MaxRadiusFactor) * rock.Scale);
                point.y *= Flattening;
                shell[i] = centre + rotation * point;
            }

            Color32 color = palette.RockColor;
            var faces = sphere.Triangles;
            for (var i = 0; i < faces.Count; i += 3)
            {
                FlatTriangle.Append(shell[faces[i]], shell[faces[i + 1]], shell[faces[i + 2]], color,
                    vertices, colors, triangles);
            }
        }
    }
}
