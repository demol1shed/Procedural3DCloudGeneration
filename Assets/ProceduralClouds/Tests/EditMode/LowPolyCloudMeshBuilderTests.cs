using System.Collections.Generic;
using NUnit.Framework;
using ProceduralClouds.Core.Data;
using ProceduralClouds.Core.Math;
using ProceduralClouds.Core.Simulation;
using ProceduralClouds.Rendering.LowPoly;
using UnityEngine;

namespace ProceduralClouds.Tests.EditMode
{
    public sealed class LowPolyCloudMeshBuilderTests
    {
        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<Color32> colors = new List<Color32>();
        private readonly List<int> triangles = new List<int>();

        [TestCase(1, 0f)]
        [TestCase(1, 0.3f)]
        [TestCase(2, 0.3f)]
        [TestCase(1, 0.9f)]
        public void MeshesAreSplitFiniteAndFlatBottomed(int subdivisions, float bottomSinkRatio)
        {
            var style = TestStyleSettings.Create();
            style.Subdivisions = subdivisions;
            var sphere = IcosphereBuilder.Build(subdivisions);
            var noise = new NoiseField(style.NoiseSeed);

            for (var seed = 0; seed < 30; seed++)
            {
                var settings = TestSkySettings.Create(seed);
                settings.BottomSinkRatio = bottomSinkRatio;
                var sky = new CloudSkySimulation(settings);

                foreach (var cloud in sky.Clouds)
                {
                    Build(cloud, sky.Puffs, style, sphere, noise);

                    Assert.That(vertices.Count, Is.EqualTo(cloud.PuffCount * sphere.Triangles.Count));
                    Assert.That(triangles.Count, Is.EqualTo(vertices.Count), "faces must not share vertices");
                    Assert.That(colors.Count, Is.EqualTo(vertices.Count));

                    // Counting first and asserting once per cloud keeps millions of faces fast.
                    var brokenFaces = 0;
                    var flatFaces = 0;
                    for (var i = 0; i < triangles.Count; i += 3)
                    {
                        var a = vertices[i];
                        var b = vertices[i + 1];
                        var c = vertices[i + 2];
                        var isSplit = triangles[i] == i && triangles[i + 1] == i + 1 && triangles[i + 2] == i + 2;
                        var isOneColor = colors[i].Equals(colors[i + 1]) && colors[i].Equals(colors[i + 2]);
                        var isAboveBase = a.y >= 0f && b.y >= 0f && c.y >= 0f;
                        if (!isSplit || !isOneColor || !isAboveBase || !IsFinite(a) || !IsFinite(b) || !IsFinite(c))
                        {
                            brokenFaces++;
                        }

                        if (a.y == 0f && b.y == 0f && c.y == 0f && Vector3.Cross(b - a, c - a).y < 0f &&
                            colors[i].Equals((Color32)style.BottomColor))
                        {
                            flatFaces++;
                        }
                    }

                    Assert.That(brokenFaces, Is.Zero, $"seed {seed}");

                    if (bottomSinkRatio > 0f)
                    {
                        Assert.That(flatFaces, Is.GreaterThan(0), $"seed {seed} has a cloud without a flat bottom");
                    }
                }
            }
        }

        [Test]
        public void SameInputGivesIdenticalMeshAndNoiseSeedChangesIt()
        {
            var style = TestStyleSettings.Create();
            var sphere = IcosphereBuilder.Build(style.Subdivisions);
            var sky = new CloudSkySimulation(TestSkySettings.Create());
            var cloud = sky.Clouds[0];

            Build(cloud, sky.Puffs, style, sphere, new NoiseField(1));
            var first = vertices.ToArray();
            var firstColors = colors.ToArray();

            Build(cloud, sky.Puffs, style, sphere, new NoiseField(1));
            Assert.That(vertices, Is.EqualTo(first));
            Assert.That(colors, Is.EqualTo(firstColors));

            Build(cloud, sky.Puffs, style, sphere, new NoiseField(2));
            Assert.That(vertices, Is.Not.EqualTo(first));
        }

        [Test]
        public void LargestCloudFitsSixteenBitIndicesAndHasUnitNormals()
        {
            var settings = TestSkySettings.Create();
            settings.PuffCountMin = 32;
            settings.PuffCountMax = 32;
            var sky = new CloudSkySimulation(settings);
            var style = TestStyleSettings.Create();
            style.Subdivisions = 99;
            style = style.Validated();

            Build(sky.Clouds[0], sky.Puffs, style, IcosphereBuilder.Build(style.Subdivisions), new NoiseField(0));
            Assert.That(vertices.Count, Is.LessThanOrEqualTo(ushort.MaxValue));

            var mesh = new Mesh();
            try
            {
                mesh.SetVertices(vertices);
                mesh.SetTriangles(triangles, 0);
                mesh.RecalculateNormals();

                foreach (var normal in mesh.normals)
                {
                    Assert.That(normal.magnitude, Is.EqualTo(1f).Within(1e-3f));
                }
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
        }

        [Test]
        public void HostileSettingsAreClamped()
        {
            var valid = new LowPolyCloudSettings
            {
                Subdivisions = -3,
                DisplacementStrength = 9f,
                DisplacementNoiseScale = -1f,
                DisplacementOctaves = 100,
                BottomSmoothing = -1f,
            }.Validated();

            Assert.That(valid.Subdivisions, Is.Zero);
            Assert.That(valid.DisplacementStrength, Is.EqualTo(0.5f));
            Assert.That(valid.DisplacementNoiseScale, Is.GreaterThan(0f));
            Assert.That(valid.DisplacementOctaves, Is.EqualTo(4));
            Assert.That(valid.BottomSmoothing, Is.Zero);
        }

        private void Build(in CloudData cloud, IReadOnlyList<PuffData> puffs, in LowPolyCloudSettings style,
            Icosphere sphere, NoiseField noise) =>
            LowPolyCloudMeshBuilder.Build(cloud, puffs, style, sphere, noise, vertices, colors, triangles);

        private static bool IsFinite(Vector3 v) =>
            float.IsFinite(v.x) && float.IsFinite(v.y) && float.IsFinite(v.z);
    }
}
