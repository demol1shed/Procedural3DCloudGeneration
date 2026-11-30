using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ProceduralClouds.Core.Environment;
using UnityEngine;

namespace ProceduralClouds.Tests.EditMode
{
    public sealed class EnvironmentLayoutTests
    {
        private const float Tolerance = 0.01f;

        [Test]
        public void SameSeedRepeatsTheLayoutAndAnotherSeedChangesIt()
        {
            var first = Generate(TestEnvironmentSettings.Create(5));
            var reused = Generate(TestEnvironmentSettings.Create(9));
            Assert.That(Heights(reused), Is.Not.EqualTo(Heights(first)));
            Assert.That(reused.Trees.Select(tree => tree.Position),
                Is.Not.EqualTo(first.Trees.Select(tree => tree.Position)));

            reused.Generate(TestEnvironmentSettings.Create(5));

            Assert.That(Heights(reused), Is.EqualTo(Heights(first)));
            Assert.That(reused.Trees, Is.EqualTo(first.Trees));
            Assert.That(reused.Rocks, Is.EqualTo(first.Rocks));
        }

        [Test]
        public void ValleyStaysLowAndMountainsRiseAroundIt()
        {
            var settings = TestEnvironmentSettings.Create();
            var layout = Generate(settings);
            var points = Enumerable.Range(0, settings.GridResolution + 1)
                .SelectMany(row => Enumerable.Range(0, settings.GridResolution + 1)
                    .Select(column => layout.Terrain.Vertex(column, row)))
                .ToArray();

            var valleyTop = points.Where(p => new Vector2(p.x, p.z).magnitude <= settings.ValleyRadius)
                .Max(p => p.y);
            var peak = points.Max(p => p.y);

            Assert.That(valleyTop, Is.LessThanOrEqualTo(settings.PlainsHeight));
            Assert.That(peak, Is.GreaterThan(settings.MountainHeight * 0.5f));
        }

        [Test]
        public void SurfaceSamplesLieOnTheCellTriangles()
        {
            var terrain = Generate(TestEnvironmentSettings.Create()).Terrain;
            for (var row = 0; row < terrain.Resolution; row++)
            {
                for (var column = 0; column < terrain.Resolution; column++)
                {
                    foreach (var isUpper in new[] { false, true })
                    {
                        terrain.GetCellTriangle(column, row, isUpper, out var a, out var b, out var c);
                        var inside = a * 0.2f + b * 0.3f + c * 0.5f;
                        terrain.SampleSurface(inside.x, inside.z, out var height, out var normal);

                        Assert.That(height, Is.EqualTo(inside.y).Within(Tolerance));
                        Assert.That(normal.y, Is.GreaterThan(0f));
                    }
                }
            }

            var corner = terrain.Vertex(terrain.Resolution, terrain.Resolution);
            terrain.SampleSurface(corner.x, corner.z, out var cornerHeight, out _);
            Assert.That(cornerHeight, Is.EqualTo(corner.y).Within(Tolerance));
        }

        [Test]
        public void TreesAndRocksRespectTheirRules()
        {
            var settings = TestEnvironmentSettings.Create();
            var layout = Generate(settings);
            var half = settings.Size * 0.5f;

            Assert.That(layout.Trees, Is.Not.Empty);
            Assert.That(layout.Rocks, Is.Not.Empty);
            foreach (var tree in layout.Trees)
            {
                layout.Terrain.SampleSurface(tree.Position.x, tree.Position.z, out var height, out var normal);
                Assert.That(tree.Position.y, Is.EqualTo(height).Within(Tolerance));
                Assert.That(height, Is.LessThan(settings.TreeLineHeight));
                Assert.That(Vector3.Angle(normal, Vector3.up),
                    Is.LessThanOrEqualTo(settings.TreeMaxSlopeDegrees + Tolerance));
                Assert.That(tree.Scale, Is.InRange(settings.TreeHeightMin, settings.TreeHeightMax));
                Assert.That(Mathf.Abs(tree.Position.x), Is.LessThanOrEqualTo(half));
                Assert.That(Mathf.Abs(tree.Position.z), Is.LessThanOrEqualTo(half));
            }

            foreach (var rock in layout.Rocks)
            {
                layout.Terrain.SampleSurface(rock.Position.x, rock.Position.z, out var height, out _);
                Assert.That(rock.Position.y, Is.EqualTo(height).Within(Tolerance));
                Assert.That(rock.Scale, Is.InRange(settings.RockSizeMin, settings.RockSizeMax));
            }

            var area = new Vector2(settings.Size, settings.Size);
            ToroidalAssert.PointsAreSeparated(ToArea(layout.Trees, half), area, settings.TreeMinSeparation);
            ToroidalAssert.PointsAreSeparated(ToArea(layout.Rocks, half), area, settings.RockMinSeparation);
        }

        [Test]
        public void CountLimitsHold()
        {
            var settings = TestEnvironmentSettings.Create();
            settings.MaxTreeCount = 7;
            settings.MaxRockCount = 3;

            var layout = Generate(settings);

            Assert.That(layout.Trees.Count, Is.EqualTo(7));
            Assert.That(layout.Rocks.Count, Is.EqualTo(3));
        }

        private static List<Vector2> ToArea(IReadOnlyList<ScatterInstance> instances, float half) => instances
            .Select(item => new Vector2(item.Position.x + half, item.Position.z + half)).ToList();

        private static EnvironmentLayout Generate(EnvironmentSettings settings)
        {
            var layout = new EnvironmentLayout();
            layout.Generate(settings);
            return layout;
        }

        private static float[] Heights(EnvironmentLayout layout)
        {
            var terrain = layout.Terrain;
            return Enumerable.Range(0, terrain.Resolution + 1)
                .SelectMany(row => Enumerable.Range(0, terrain.Resolution + 1)
                    .Select(column => terrain.Vertex(column, row).y))
                .ToArray();
        }
    }
}
