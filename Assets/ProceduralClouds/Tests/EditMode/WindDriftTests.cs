using System.Linq;
using NUnit.Framework;
using ProceduralClouds.Core.Simulation;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace ProceduralClouds.Tests.EditMode
{
    public sealed class WindDriftTests
    {
        private const float TimeStep = 0.1f;

        [Test]
        public void WrapPositionKeepsPointsInside()
        {
            var size = new Vector2(100f, 50f);

            Assert.That(LifecycleUpdater.WrapPosition(new Vector2(105f, -5f), size),
                Is.EqualTo(new Vector2(5f, 45f)));
            Assert.That(LifecycleUpdater.WrapPosition(new Vector2(-250f, 175f), size),
                Is.EqualTo(new Vector2(50f, 25f)));
        }

        [Test]
        public void EdgeFadeRunsFromInvisibleBorderToOpaqueInterior()
        {
            var size = new Vector2(1000f, 800f);

            Assert.That(Fade(0f, 400f, size), Is.Zero);
            Assert.That(Fade(1000f, 400f, size), Is.Zero);
            Assert.That(Fade(500f, 800f, size), Is.Zero);
            Assert.That(Fade(50f, 400f, size), Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(Fade(100f, 400f, size), Is.EqualTo(1f));
            Assert.That(Fade(500f, 400f, size), Is.EqualTo(1f));

            // Both sides of a wrap are practically invisible.
            Assert.That(Fade(999.9f, 400f, size), Is.LessThan(0.001f));
            Assert.That(Fade(0.1f, 400f, size), Is.LessThan(0.001f));
        }

        [Test]
        public void CloudsDriftWithTheWind()
        {
            var settings = TestSkySettings.Create();
            settings.WindHeadingDegrees = 90f;
            var sky = new CloudSkySimulation(settings);
            var start = sky.Clouds.First(cloud => cloud.AnchorPosition.x < 900f).AnchorPosition;
            var index = sky.Clouds.ToList().FindIndex(cloud => cloud.AnchorPosition == start);
            var before = sky.Clouds[index].Position;

            sky.Tick(1f);

            var moved = sky.Clouds[index].Position - before;
            Assert.That(moved.x, Is.EqualTo(settings.WindSpeed).Within(1e-3f));
            Assert.That(moved.y, Is.Zero);
            Assert.That(moved.z, Is.EqualTo(0f).Within(1e-3f));
        }

        [Test]
        public void LongDriftStaysInBoundsSpacedAndWithoutPopIn()
        {
            var settings = TestSkySettings.Create();
            var sky = new CloudSkySimulation(settings);
            var size = sky.Bounds.HorizontalSize;
            var previous = sky.Clouds.ToArray();
            var wraps = 0;

            // The highest fade a cloud can have one step away from the border.
            var maxFadeAtWrap = LifecycleUpdater.ComputeEdgeFade(
                new Vector2(settings.WindSpeed * TimeStep, size.y * 0.5f), size, settings.EdgeFadeWidth);

            for (var step = 0; step < 2000; step++)
            {
                sky.Tick(TimeStep);

                for (var i = 0; i < sky.Clouds.Count; i++)
                {
                    var cloud = sky.Clouds[i];
                    Assert.That(Mathf.Abs(cloud.Position.x), Is.LessThanOrEqualTo(size.x * 0.5f));
                    Assert.That(Mathf.Abs(cloud.Position.z), Is.LessThanOrEqualTo(size.y * 0.5f));

                    if (Vector3.Distance(cloud.Position, previous[i].Position) > size.y * 0.5f)
                    {
                        wraps++;
                        Assert.That(previous[i].Fade, Is.LessThanOrEqualTo(maxFadeAtWrap));
                        Assert.That(cloud.Fade, Is.LessThanOrEqualTo(maxFadeAtWrap));
                    }

                    previous[i] = cloud;
                }

                if (step % 100 == 0)
                {
                    var positions = sky.Clouds
                        .Select(cloud => new Vector2(cloud.Position.x, cloud.Position.z) + size * 0.5f)
                        .ToArray();
                    ToroidalAssert.PointsAreSeparated(positions, size, settings.MinSeparation);
                }
            }

            Assert.That(wraps, Is.GreaterThan(0));
        }

        [Test]
        public void RegenerationKeepsDriftWhenWindChanges()
        {
            var settings = TestSkySettings.Create();
            var sky = new CloudSkySimulation(settings);
            sky.Tick(3f);
            var offset = sky.Wind.Offset;
            var positions = sky.Clouds.Select(cloud => cloud.Position).ToArray();

            settings.WindSpeed = 50f;
            settings.WindHeadingDegrees = 200f;
            sky.Generate(settings);

            Assert.That(sky.Wind.Offset, Is.EqualTo(offset));
            Assert.That(sky.Clouds.Select(cloud => cloud.Position), Is.EqualTo(positions));
        }

        [Test]
        public void TickDoesNotAllocate()
        {
            var sky = new CloudSkySimulation(TestSkySettings.Create());
            sky.Tick(TimeStep);
            TestDelegate tick = () => sky.Tick(TimeStep);

            Assert.That(tick, Is.Not.AllocatingGCMemory());
        }

        private static float Fade(float x, float z, Vector2 size) =>
            LifecycleUpdater.ComputeEdgeFade(new Vector2(x, z), size, 100f);
    }
}
