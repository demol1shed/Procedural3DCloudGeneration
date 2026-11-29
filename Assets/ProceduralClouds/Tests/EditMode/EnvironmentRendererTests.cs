using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ProceduralClouds.Core.Environment;
using ProceduralClouds.Rendering.Environment;
using ProceduralClouds.Rendering.LowPoly;
using UnityEngine;

namespace ProceduralClouds.Tests.EditMode
{
    public sealed class EnvironmentRendererTests
    {
        private const int TreeVertices = 96;
        private const int RockVertices = 60;

        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<Color32> colors = new List<Color32>();
        private readonly List<int> triangles = new List<int>();

        [SetUp]
        public void ClearLists() => Clear();

        [Test]
        public void TerrainFacesLookUpAndFollowTheHeightField()
        {
            var layout = Generate(TestEnvironmentSettings.Create());
            var palette = CreatePalette();

            TerrainMeshBuilder.Append(layout.Terrain, palette, vertices, colors, triangles);

            var resolution = layout.Terrain.Resolution;
            AssertSplitAndFinite(resolution * resolution * 6);
            for (var i = 0; i < vertices.Count; i += 3)
            {
                var normal = Vector3.Cross(vertices[i + 1] - vertices[i], vertices[i + 2] - vertices[i]);
                Assert.That(normal.y, Is.GreaterThan(0f), $"face {i / 3}");
            }

            Assert.That(colors, Does.Contain((Color32)palette.GrassColor));
            Assert.That(colors, Does.Contain((Color32)palette.CliffColor));
        }

        [Test]
        public void TreesStandOnTheirPositionAndFaceOutwards()
        {
            var tree = new ScatterInstance(new Vector3(10f, 20f, 30f), 17f, 12f, 3);

            TreeMeshBuilder.Append(tree, CreatePalette(), vertices, colors, triangles);

            AssertSplitAndFinite(TreeVertices);
            Assert.That(vertices.Min(v => v.y), Is.LessThan(tree.Position.y), "the trunk must reach the ground");
            Assert.That(vertices.Min(v => v.y), Is.GreaterThan(tree.Position.y - tree.Scale * 0.1f));
            Assert.That(vertices.Max(v => v.y), Is.EqualTo(tree.Position.y + tree.Scale).Within(0.001f));
            Assert.That(SignedVolume(tree.Position), Is.GreaterThan(0f));
        }

        [Test]
        public void RocksAreSeatedInTheGroundAndFaceOutwards()
        {
            var sphere = IcosphereBuilder.Build(0);
            var normal = new Vector3(0.5f, 0.8f, -0.2f).normalized;
            for (var seed = 0; seed < 20; seed++)
            {
                Clear();
                var rock = new ScatterInstance(new Vector3(-5f, 40f, 8f), seed * 31f, 6f, seed);

                RockMeshBuilder.Append(rock, normal, sphere, CreatePalette(), vertices, colors, triangles);

                AssertSplitAndFinite(RockVertices);
                var heightsAboveGround = vertices.Select(v => Vector3.Dot(v - rock.Position, normal)).ToArray();
                Assert.That(heightsAboveGround.Min(), Is.LessThan(0f), "rocks must not float");
                Assert.That(heightsAboveGround.Max(), Is.GreaterThan(0f), "rocks must show");
                Assert.That(SignedVolume(rock.Position), Is.GreaterThan(0f));
            }
        }

        [Test]
        public void RepeatedRebuildsReuseOneMeshAndDisposeReleasesIt()
        {
            // The open scene may be showing an environment of its own, so only differences count.
            var meshesBefore = CountMeshes();
            var objectsBefore = CountObjects();
            var renderer = new EnvironmentRenderer(null);
            var mesh = renderer.Mesh;
            try
            {
                var layout = new EnvironmentLayout();
                for (var seed = 0; seed < 5; seed++)
                {
                    layout.Generate(TestEnvironmentSettings.Create(seed));
                    renderer.Rebuild(layout, CreatePalette());

                    var resolution = layout.Terrain.Resolution;
                    Assert.That(renderer.Mesh, Is.SameAs(mesh));
                    Assert.That(mesh.vertexCount, Is.EqualTo(resolution * resolution * 6 +
                        layout.Trees.Count * TreeVertices + layout.Rocks.Count * RockVertices));
                }

                Assert.That(CountMeshes() - meshesBefore, Is.EqualTo(1));
                Assert.That(CountObjects() - objectsBefore, Is.EqualTo(1));
            }
            finally
            {
                renderer.Dispose();
            }

            Assert.That(CountMeshes(), Is.EqualTo(meshesBefore));
            Assert.That(CountObjects(), Is.EqualTo(objectsBefore));
        }

        private void Clear()
        {
            vertices.Clear();
            colors.Clear();
            triangles.Clear();
        }

        private void AssertSplitAndFinite(int vertexCount)
        {
            Assert.That(vertices.Count, Is.EqualTo(vertexCount));
            Assert.That(colors.Count, Is.EqualTo(vertexCount));
            Assert.That(triangles, Is.EqualTo(Enumerable.Range(0, vertexCount)), "faces must not share vertices");
            Assert.That(vertices.All(v => float.IsFinite(v.x) && float.IsFinite(v.y) && float.IsFinite(v.z)),
                Is.True);
        }

        // Positive when the faces of a closed shape are wound to face outwards.
        private float SignedVolume(Vector3 origin)
        {
            var volume = 0f;
            for (var i = 0; i < vertices.Count; i += 3)
            {
                volume += Vector3.Dot(vertices[i] - origin,
                    Vector3.Cross(vertices[i + 1] - origin, vertices[i + 2] - origin));
            }

            return volume / 6f;
        }

        private static EnvironmentLayout Generate(EnvironmentSettings settings)
        {
            var layout = new EnvironmentLayout();
            layout.Generate(settings);
            return layout;
        }

        private static EnvironmentPalette CreatePalette() => new EnvironmentPalette
        {
            GrassColor = Color.green,
            CliffColor = Color.gray,
            CliffSlopeDegrees = 35f,
            FoliageColor = Color.green,
            TrunkColor = Color.black,
            RockColor = Color.white,
        };

        private static int CountMeshes() =>
            Resources.FindObjectsOfTypeAll<Mesh>().Count(mesh => mesh.name == EnvironmentRenderer.MeshName);

        // The name alone would also match the scene's controller object.
        private static int CountObjects() =>
            Resources.FindObjectsOfTypeAll<GameObject>().Count(item =>
                item.name == EnvironmentRenderer.ObjectName && item.hideFlags == HideFlags.HideAndDontSave);
    }
}
