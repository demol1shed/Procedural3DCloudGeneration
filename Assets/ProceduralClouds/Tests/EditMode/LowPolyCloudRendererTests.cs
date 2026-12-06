using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ProceduralClouds.Core.Math;
using ProceduralClouds.Core.Simulation;
using ProceduralClouds.Rendering.LowPoly;
using ProceduralClouds.Rendering.Pooling;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace ProceduralClouds.Tests.EditMode
{
    public sealed class LowPolyCloudRendererTests
    {
        private LowPolyCloudRenderer renderer;
        private int meshesBefore;
        private int objectsBefore;

        [SetUp]
        public void CreateRenderer()
        {
            // The open scene may be showing clouds of its own, so only differences count.
            meshesBefore = CountPooledMeshes();
            objectsBefore = CountPooledObjects();
            renderer = new LowPolyCloudRenderer(null);
        }

        [TearDown]
        public void DisposeRenderer() => renderer.Dispose();

        [Test]
        public void RepeatedRegenerationReusesMeshesAndDisposeReleasesThem()
        {
            var largestSky = 0;
            var sky = new CloudSkySimulation(TestSkySettings.Create(0));
            for (var seed = 0; seed < 20; seed++)
            {
                sky.Generate(TestSkySettings.Create(seed));
                Rebuild(TestStyleSettings.Create(), sky, false);
                largestSky = Mathf.Max(largestSky, sky.Clouds.Count);

                Assert.That(renderer.Pool.ActiveCount, Is.EqualTo(sky.Clouds.Count));
                for (var i = 0; i < sky.Clouds.Count; i++)
                {
                    Assert.That(renderer.Pool[i].Mesh.vertexCount,
                        Is.EqualTo(sky.Clouds[i].PuffCount * 240));
                }
            }

            Assert.That(renderer.Pool.Capacity, Is.EqualTo(largestSky));
            Assert.That(CountPooledMeshes() - meshesBefore, Is.EqualTo(largestSky));
            Assert.That(CountPooledObjects() - objectsBefore, Is.EqualTo(largestSky));

            renderer.Dispose();

            Assert.That(CountPooledMeshes(), Is.EqualTo(meshesBefore));
            Assert.That(CountPooledObjects(), Is.EqualTo(objectsBefore));
        }

        [Test]
        public void WindOnlyChangesRebuildNoMeshes()
        {
            var settings = TestSkySettings.Create();
            var sky = new CloudSkySimulation(settings);
            Rebuild(TestStyleSettings.Create(), sky, false);
            var built = renderer.MeshBuildCount;

            settings.WindSpeed = 55f;
            settings.WindHeadingDegrees = 200f;
            sky.Tick(3f);
            sky.Generate(settings);
            Rebuild(TestStyleSettings.Create(), sky, false);

            Assert.That(built, Is.EqualTo(sky.Clouds.Count));
            Assert.That(renderer.MeshBuildCount, Is.EqualTo(built));
        }

        [Test]
        public void CoverageChangesBuildOnlyTheAddedClouds()
        {
            var settings = TestSkySettings.Create();
            var style = TestStyleSettings.Create();
            settings.Coverage = 0.45f;
            var sky = new CloudSkySimulation(settings);
            Rebuild(style, sky, true);
            var sparseCount = sky.Clouds.Count;

            settings.Coverage = 0.75f;
            sky.Generate(settings);
            Rebuild(style, sky, false);
            var denseCount = sky.Clouds.Count;

            Assert.That(denseCount, Is.GreaterThan(sparseCount));
            Assert.That(renderer.MeshBuildCount, Is.EqualTo(denseCount));
            AssertEverySlotShowsItsCloud(sky, style);

            settings.Coverage = 0.45f;
            sky.Generate(settings);
            Rebuild(style, sky, false);
            settings.Coverage = 0.75f;
            sky.Generate(settings);
            Rebuild(style, sky, false);

            Assert.That(renderer.MeshBuildCount, Is.EqualTo(denseCount), "hidden meshes must be reused");
            AssertEverySlotShowsItsCloud(sky, style);
        }

        [Test]
        public void ForcedRebuildAlsoOutdatesHiddenSlots()
        {
            var settings = TestSkySettings.Create();
            var sky = new CloudSkySimulation(settings);
            var style = TestStyleSettings.Create();
            Rebuild(style, sky, false);
            var fullCount = sky.Clouds.Count;

            settings.MaxCloudCount = 1;
            sky.Generate(settings);
            style.Subdivisions = 0;
            Rebuild(style, sky, true);

            settings.MaxCloudCount = 64;
            sky.Generate(settings);
            Rebuild(style, sky, false);

            for (var i = 0; i < fullCount; i++)
            {
                Assert.That(renderer.Pool[i].Mesh.vertexCount, Is.EqualTo(sky.Clouds[i].PuffCount * 60));
            }
        }

        [Test]
        public void SyncMotionPlacesScalesAndHidesClouds()
        {
            var settings = TestSkySettings.Create();
            settings.WindHeadingDegrees = 90f;
            settings.WindSpeed = 1f;
            var sky = new CloudSkySimulation(settings);
            Rebuild(TestStyleSettings.Create(), sky, false);

            // Drifts one cloud exactly onto the border, where it is fully faded.
            var border = Enumerable.Range(0, sky.Clouds.Count)
                .First(i => sky.Clouds[i].AnchorPosition.x > settings.BoundsSize.x * 0.5f);
            sky.Tick(settings.BoundsSize.x - sky.Clouds[border].AnchorPosition.x);
            renderer.SyncMotion(sky);

            Assert.That(sky.Clouds[border].Fade, Is.Zero);
            Assert.That(renderer.Pool[border].GameObject.activeSelf, Is.False);
            Assert.That(sky.Clouds.Any(cloud => cloud.Fade > 0f), Is.True);
            for (var i = 0; i < sky.Clouds.Count; i++)
            {
                var cloud = sky.Clouds[i];
                var slot = renderer.Pool[i];
                Assert.That(slot.GameObject.activeSelf, Is.EqualTo(cloud.Fade > 0f));
                if (cloud.Fade > 0f)
                {
                    Assert.That(slot.Transform.position, Is.EqualTo(cloud.Position));
                    Assert.That(slot.Transform.localScale, Is.EqualTo(Vector3.one * cloud.Fade));
                }
            }
        }

        [Test]
        public void WarmedUpRebuildAndMotionSyncAllocateNothing()
        {
            var sky = new CloudSkySimulation(TestSkySettings.Create());
            var style = TestStyleSettings.Create();
            Rebuild(style, sky, true);
            renderer.SyncMotion(sky);

            Assert.That(() => Rebuild(style, sky, true), Is.Not.AllocatingGCMemory());
            Assert.That(() => renderer.SyncMotion(sky), Is.Not.AllocatingGCMemory());
        }

        private void Rebuild(LowPolyCloudSettings style, CloudSkySimulation sky, bool force)
        {
            renderer.Configure(style);
            renderer.Rebuild(sky, force);
        }

        private void AssertEverySlotShowsItsCloud(CloudSkySimulation sky, LowPolyCloudSettings style)
        {
            var sphere = IcosphereBuilder.Build(style.Subdivisions);
            var noise = new NoiseField(style.NoiseSeed);
            var vertices = new List<Vector3>();
            var colors = new List<Color32>();
            var triangles = new List<int>();
            for (var i = 0; i < sky.Clouds.Count; i++)
            {
                LowPolyCloudMeshBuilder.Build(sky.Clouds[i], sky.Puffs, style, sphere, noise, vertices, colors,
                    triangles);
                Assert.That(renderer.Pool[i].Mesh.vertices, Is.EqualTo(vertices.ToArray()), $"cloud {i}");
            }
        }

        private static int CountPooledMeshes() =>
            Resources.FindObjectsOfTypeAll<Mesh>().Count(mesh => mesh.name == CloudSlot.MeshName);

        private static int CountPooledObjects() =>
            Resources.FindObjectsOfTypeAll<GameObject>().Count(item => item.name == CloudSlot.ObjectName);
    }
}
