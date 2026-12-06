using NUnit.Framework;
using ProceduralClouds.Core.Simulation;
using ProceduralClouds.Rendering.Abstractions;
using ProceduralClouds.Rendering.LowPoly;
using ProceduralClouds.Rendering.Pooling;
using ProceduralClouds.Rendering.Toon;
using UnityEngine;

namespace ProceduralClouds.Tests.EditMode
{
    /// <summary>The phase 3 exit criterion: a style swap changes looks only, never the sky.</summary>
    public sealed class StyleSwitchTests
    {
        private const float SecondsBeforeSwitch = 4f;
        private const float SecondsAfterSwitch = 6f;

        [Test]
        public void SwitchingStylesMidFlightKeepsPositionsSizesAndWindMomentum()
        {
            var switched = new CloudSkySimulation(TestSkySettings.Create());
            var untouched = new CloudSkySimulation(TestSkySettings.Create());
            var lowPoly = new LowPolyCloudRenderer(null);
            lowPoly.Configure(TestStyleSettings.Create());
            ICloudStyleRenderer renderer = lowPoly;
            try
            {
                renderer.Rebuild(switched, true);
                Advance(switched, renderer, SecondsBeforeSwitch);
                Advance(untouched, null, SecondsBeforeSwitch);
                AssertShowsSky(switched, renderer);

                renderer.Dispose();
                var toon = new ToonCloudRenderer(null);
                toon.Configure(TestToonSettings.Create());
                renderer = toon;
                renderer.Rebuild(switched, true);
                renderer.SyncMotion(switched);

                AssertShowsSky(switched, renderer);
                AssertSameSky(untouched, switched);

                Advance(switched, renderer, SecondsAfterSwitch);
                Advance(untouched, null, SecondsAfterSwitch);

                AssertShowsSky(switched, renderer);
                AssertSameSky(untouched, switched);
            }
            finally
            {
                renderer.Dispose();
            }
        }

        private static void Advance(CloudSkySimulation sky, ICloudStyleRenderer renderer, float seconds)
        {
            const float frame = 1f / 60f;
            for (var elapsed = 0f; elapsed < seconds; elapsed += frame)
            {
                sky.Tick(frame);
                renderer?.SyncMotion(sky);
            }
        }

        private static void AssertShowsSky(CloudSkySimulation sky, ICloudStyleRenderer renderer)
        {
            var pool = ((PooledCloudRenderer)renderer).Pool;
            Assert.That(pool.ActiveCount, Is.EqualTo(sky.Clouds.Count));
            for (var i = 0; i < sky.Clouds.Count; i++)
            {
                var cloud = sky.Clouds[i];
                Assert.That(pool[i].GameObject.activeSelf, Is.EqualTo(cloud.Fade > 0f), $"cloud {i}");
                if (cloud.Fade > 0f)
                {
                    Assert.That(pool[i].Transform.position, Is.EqualTo(cloud.Position), $"cloud {i}");
                    Assert.That(pool[i].Transform.localScale, Is.EqualTo(Vector3.one * cloud.Fade), $"cloud {i}");
                }
            }
        }

        private static void AssertSameSky(CloudSkySimulation expected, CloudSkySimulation actual)
        {
            Assert.That(actual.Wind, Is.EqualTo(expected.Wind));
            Assert.That(actual.Clouds.Count, Is.EqualTo(expected.Clouds.Count));
            for (var i = 0; i < expected.Clouds.Count; i++)
            {
                Assert.That(actual.Clouds[i].Position, Is.EqualTo(expected.Clouds[i].Position), $"cloud {i}");
                Assert.That(actual.Clouds[i].Fade, Is.EqualTo(expected.Clouds[i].Fade), $"cloud {i}");
            }
        }
    }
}
