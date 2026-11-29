using System.Collections.Generic;
using ProceduralClouds.Core.Environment;
using UnityEngine;

namespace ProceduralClouds.Rendering.Environment
{
    /// <summary>Turns a height field into flat-shaded triangles, coloured by steepness.</summary>
    public static class TerrainMeshBuilder
    {
        /// <summary>Appends the whole terrain to the lists.</summary>
        public static void Append(TerrainHeightField terrain, in EnvironmentPalette palette, List<Vector3> vertices,
            List<Color32> colors, List<int> triangles)
        {
            Color32 grass = palette.GrassColor;
            Color32 cliff = palette.CliffColor;
            var minGrassNormalY = Mathf.Cos(palette.CliffSlopeDegrees * Mathf.Deg2Rad);

            for (var row = 0; row < terrain.Resolution; row++)
            {
                for (var column = 0; column < terrain.Resolution; column++)
                {
                    for (var half = 0; half < 2; half++)
                    {
                        terrain.GetCellTriangle(column, row, half == 1, out var a, out var b, out var c);
                        var isSteep = Vector3.Cross(b - a, c - a).normalized.y < minGrassNormalY;
                        FlatTriangle.Append(a, b, c, isSteep ? cliff : grass, vertices, colors, triangles);
                    }
                }
            }
        }
    }
}
