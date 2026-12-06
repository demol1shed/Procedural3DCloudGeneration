using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ProceduralClouds.Core.Simulation;
using ProceduralClouds.Rendering.LowPoly;
using ProceduralClouds.Rendering.Toon;
using UnityEngine;

namespace ProceduralClouds.Tests.EditMode
{
    public sealed class ToonCloudMeshBuilderTests
    {
        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<Vector3> normals = new List<Vector3>();
        private readonly List<Color32> colors = new List<Color32>();
        private readonly List<int> triangles = new List<int>();

        [TestCase(0, 0f)]
        [TestCase(2, 0.3f)]
        [TestCase(3, 0.9f)]
        public void PuffsShareVerticesStayAboveTheBaseAndHaveUnitNormals(int subdivisions, float bottomSinkRatio)
        {
            var style = TestToonSettings.Create();
            style.Subdivisions = subdivisions;
            var sphere = IcosphereBuilder.Build(subdivisions);

            for (var seed = 0; seed < 20; seed++)
            {
                var settings = TestSkySettings.Create(seed);
                settings.BottomSinkRatio = bottomSinkRatio;
                var sky = new CloudSkySimulation(settings);

                foreach (var cloud in sky.Clouds)
                {
                    Build(cloud, sky.Puffs, style, sphere);

                    Assert.That(vertices.Count, Is.EqualTo(cloud.PuffCount * sphere.Directions.Count));
                    Assert.That(normals.Count, Is.EqualTo(vertices.Count));
                    Assert.That(colors.Count, Is.EqualTo(vertices.Count));
                    Assert.That(triangles.Count, Is.EqualTo(cloud.PuffCount * sphere.Triangles.Count));
                    Assert.That(triangles.All(index => index >= 0 && index < vertices.Count), Is.True);
                    Assert.That(vertices.All(IsFinite), Is.True, $"seed {seed}");
                    Assert.That(vertices.Min(vertex => vertex.y), Is.GreaterThanOrEqualTo(0f));

                    // Without sink a puff only touches the base, so a flat bottom needs some overlap.
                    if (bottomSinkRatio > 0f)
                    {
                        Assert.That(vertices.Min(vertex => vertex.y), Is.Zero, $"seed {seed} has no flat bottom");
                    }

                    Assert.That(normals.All(normal => Mathf.Abs(normal.magnitude - 1f) < 1e-3f), Is.True);
                }
            }
        }

        [Test]
        public void HeightInRedRunsFromTheBaseToTheCloudTop()
        {
            var style = TestToonSettings.Create();
            var sky = new CloudSkySimulation(TestSkySettings.Create());

            Build(sky.Clouds[0], sky.Puffs, style, IcosphereBuilder.Build(style.Subdivisions));

            Assert.That(colors.Min(color => color.r), Is.Zero);
            Assert.That(colors.Max(color => color.r), Is.EqualTo(255).Within(1));
        }

        [Test]
        public void SameInputGivesIdenticalMesh()
        {
            var style = TestToonSettings.Create();
            var sphere = IcosphereBuilder.Build(style.Subdivisions);
            var sky = new CloudSkySimulation(TestSkySettings.Create());

            Build(sky.Clouds[0], sky.Puffs, style, sphere);
            var first = vertices.ToArray();
            var firstNormals = normals.ToArray();

            Build(sky.Clouds[0], sky.Puffs, style, sphere);

            Assert.That(vertices, Is.EqualTo(first));
            Assert.That(normals, Is.EqualTo(firstNormals));
        }

        [Test]
        public void LargestCloudFitsSixteenBitIndices()
        {
            var settings = TestSkySettings.Create();
            settings.PuffCountMin = 32;
            settings.PuffCountMax = 32;
            var sky = new CloudSkySimulation(settings);
            var style = TestToonSettings.Create();
            style.Subdivisions = 99;
            style = style.Validated();

            Build(sky.Clouds[0], sky.Puffs, style, IcosphereBuilder.Build(style.Subdivisions));

            Assert.That(vertices.Count, Is.LessThanOrEqualTo(ushort.MaxValue));
        }

        [Test]
        public void HostileSettingsAreClamped()
        {
            var valid = new ToonCloudSettings
            {
                Subdivisions = 50,
                BottomSmoothing = 9f,
                ShadowSteps = 0,
                RimPower = -2f,
            }.Validated();

            Assert.That(valid.Subdivisions, Is.EqualTo(ToonCloudSettings.MaxSubdivisions));
            Assert.That(valid.BottomSmoothing, Is.EqualTo(1f));
            Assert.That(valid.ShadowSteps, Is.EqualTo(1));
            Assert.That(valid.RimPower, Is.GreaterThan(0f));
        }

        private void Build(in ProceduralClouds.Core.Data.CloudData cloud,
            IReadOnlyList<ProceduralClouds.Core.Data.PuffData> puffs, in ToonCloudSettings style, Icosphere sphere)
        {
            ToonCloudMeshBuilder.Build(cloud, puffs, style, sphere, vertices, normals, colors, triangles);
        }

        private static bool IsFinite(Vector3 value) =>
            float.IsFinite(value.x) && float.IsFinite(value.y) && float.IsFinite(value.z);
    }
}
