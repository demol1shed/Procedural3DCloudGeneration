using System.Linq;
using NUnit.Framework;
using ProceduralClouds.Core.Simulation;
using ProceduralClouds.Rendering.Pooling;
using ProceduralClouds.Rendering.Toon;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace ProceduralClouds.Tests.EditMode
{
    public sealed class ToonCloudRendererTests
    {
        private int meshesBefore;
        private int objectsBefore;
        private int materialsBefore;
        private Material template;

        [SetUp]
        public void RememberCounts()
        {
            meshesBefore = CountPooledMeshes();
            objectsBefore = CountPooledObjects();
            materialsBefore = CountMaterialInstances();
            template = new Material(Shader.Find("Hidden/InternalErrorShader"));
        }

        [TearDown]
        public void DestroyTemplate() => Object.DestroyImmediate(template);

        [Test]
        public void MeshesAreReusedAndDisposeReleasesEverything()
        {
            var renderer = new ToonCloudRenderer(template);
            var sky = new CloudSkySimulation(TestSkySettings.Create(0));
            var largestSky = 0;
            for (var seed = 0; seed < 10; seed++)
            {
                sky.Generate(TestSkySettings.Create(seed));
                Rebuild(renderer, sky, false);
                largestSky = Mathf.Max(largestSky, sky.Clouds.Count);

                Assert.That(renderer.Pool.ActiveCount, Is.EqualTo(sky.Clouds.Count));
                for (var i = 0; i < sky.Clouds.Count; i++)
                {
                    Assert.That(renderer.Pool[i].Mesh.vertexCount, Is.EqualTo(sky.Clouds[i].PuffCount * 162));
                }
            }

            Assert.That(CountPooledMeshes() - meshesBefore, Is.EqualTo(largestSky));
            Assert.That(CountMaterialInstances() - materialsBefore, Is.EqualTo(1), "one runtime copy of the template");

            renderer.Dispose();

            Assert.That(CountPooledMeshes(), Is.EqualTo(meshesBefore));
            Assert.That(CountPooledObjects(), Is.EqualTo(objectsBefore));
            Assert.That(CountMaterialInstances(), Is.EqualTo(materialsBefore));
        }

        [Test]
        public void ShadingValuesGoToTheCopyAndNeverTheTemplate()
        {
            var style = TestToonSettings.Create();
            style.RimPower = 7f;
            var renderer = new ToonCloudRenderer(template);
            try
            {
                renderer.Configure(style);

                var copy = Resources.FindObjectsOfTypeAll<Material>().Single(IsToonCopy);
                Assert.That(copy.GetFloat("_RimPower"), Is.EqualTo(7f));
            }
            finally
            {
                renderer.Dispose();
            }
        }

        [Test]
        public void WarmedUpRebuildAndMotionSyncAllocateNothing()
        {
            var renderer = new ToonCloudRenderer(null);
            try
            {
                var sky = new CloudSkySimulation(TestSkySettings.Create());
                Rebuild(renderer, sky, true);
                renderer.SyncMotion(sky);

                Assert.That(() => Rebuild(renderer, sky, true), Is.Not.AllocatingGCMemory());
                Assert.That(() => renderer.SyncMotion(sky), Is.Not.AllocatingGCMemory());
            }
            finally
            {
                renderer.Dispose();
            }
        }

        private static void Rebuild(ToonCloudRenderer renderer, CloudSkySimulation sky, bool force)
        {
            renderer.Configure(TestToonSettings.Create());
            renderer.Rebuild(sky, force);
        }

        private static bool IsToonCopy(Material material) => material.name.EndsWith("(Toon instance)");

        private static int CountMaterialInstances() =>
            Resources.FindObjectsOfTypeAll<Material>().Count(IsToonCopy);

        private static int CountPooledMeshes() =>
            Resources.FindObjectsOfTypeAll<Mesh>().Count(mesh => mesh.name == CloudSlot.MeshName);

        private static int CountPooledObjects() =>
            Resources.FindObjectsOfTypeAll<GameObject>().Count(item => item.name == CloudSlot.ObjectName);
    }
}
