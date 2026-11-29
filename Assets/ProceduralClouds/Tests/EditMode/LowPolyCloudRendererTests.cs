using System.Linq;
using NUnit.Framework;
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
                renderer.Rebuild(sky, TestStyleSettings.Create(), false);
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
            renderer.Rebuild(sky, TestStyleSettings.Create(), false);
            var built = renderer.MeshBuildCount;

            settings.WindSpeed = 55f;
            settings.WindHeadingDegrees = 200f;
            sky.Tick(3f);
            sky.Generate(settings);
            renderer.Rebuild(sky, TestStyleSettings.Create(), false);

            Assert.That(built, Is.EqualTo(sky.Clouds.Count));
            Assert.That(renderer.MeshBuildCount, Is.EqualTo(built));
        }

        [Test]
        public void ForcedRebuildAlsoOutdatesHiddenSlots()
        {
            var settings = TestSkySettings.Create();
            var sky = new CloudSkySimulation(settings);
            var style = TestStyleSettings.Create();
            renderer.Rebuild(sky, style, false);
            var fullCount = sky.Clouds.Count;

            settings.MaxCloudCount = 1;
            sky.Generate(settings);
            style.Subdivisions = 0;
            renderer.Rebuild(sky, style, true);

            settings.MaxCloudCount = 64;
            sky.Generate(settings);
            renderer.Rebuild(sky, style, false);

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
            renderer.Rebuild(sky, TestStyleSettings.Create(), false);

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
            renderer.Rebuild(sky, style, true);
            renderer.SyncMotion(sky);

            Assert.That(() => renderer.Rebuild(sky, style, true), Is.Not.AllocatingGCMemory());
            Assert.That(() => renderer.SyncMotion(sky), Is.Not.AllocatingGCMemory());
        }

        private static int CountPooledMeshes() =>
            Resources.FindObjectsOfTypeAll<Mesh>().Count(mesh => mesh.name == CloudSlot.MeshName);

        private static int CountPooledObjects() =>
            Resources.FindObjectsOfTypeAll<GameObject>().Count(item => item.name == CloudSlot.ObjectName);
    }
}
