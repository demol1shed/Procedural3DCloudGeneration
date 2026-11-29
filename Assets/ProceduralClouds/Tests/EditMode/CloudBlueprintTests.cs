using System.Linq;
using NUnit.Framework;
using ProceduralClouds.Core.Data;
using ProceduralClouds.Core.Simulation;
using UnityEngine;

namespace ProceduralClouds.Tests.EditMode
{
    public sealed class CloudBlueprintTests
    {
        [Test]
        public void SameSeedGivesIdenticalSky()
        {
            var first = new CloudSkySimulation(TestSkySettings.Create(77));
            var second = new CloudSkySimulation(TestSkySettings.Create(5));
            second.Generate(TestSkySettings.Create(77));

            Assert.That(first.Clouds, Is.Not.Empty);
            Assert.That(second.Clouds, Is.EqualTo(first.Clouds));
            Assert.That(second.Puffs, Is.EqualTo(first.Puffs));
        }

        [Test]
        public void DifferentSeedsGiveDifferentSkies()
        {
            var first = new CloudSkySimulation(TestSkySettings.Create(1));
            var second = new CloudSkySimulation(TestSkySettings.Create(2));

            Assert.That(Anchors(second), Is.Not.EqualTo(Anchors(first)));
        }

        [Test]
        public void ClustersAreFiniteCohesiveAndBottomAligned()
        {
            for (var seed = 0; seed < 30; seed++)
            {
                var settings = TestSkySettings.Create(seed);

                // Worst case for cohesion: widest spread, smallest satellites.
                settings.ClusterSpread = 1f;
                settings.PuffRadiusMin = 0f;
                var sky = new CloudSkySimulation(settings);

                foreach (var cloud in sky.Clouds)
                {
                    Assert.That(cloud.PuffCount, Is.InRange(5, 10));
                    var core = sky.Puffs[cloud.PuffStartIndex];

                    for (var i = 0; i < cloud.PuffCount; i++)
                    {
                        var puff = sky.Puffs[cloud.PuffStartIndex + i];
                        var offset = puff.LocalOffset;

                        Assert.That(float.IsNaN(offset.x + offset.y + offset.z + puff.Radius), Is.False);
                        Assert.That(offset.y - puff.Radius,
                            Is.EqualTo(-settings.BottomSinkRatio * puff.Radius).Within(1e-3f));
                        Assert.That(Vector3.Distance(offset, core.LocalOffset),
                            Is.LessThan(puff.Radius + core.Radius));
                        Assert.That(new Vector2(offset.x, offset.z).magnitude + puff.Radius,
                            Is.LessThanOrEqualTo(cloud.FootprintRadius + 1e-3f));
                    }
                }
            }
        }

        [Test]
        public void CloudsKeepTheirMinimumSeparation()
        {
            var settings = TestSkySettings.Create();
            var sky = new CloudSkySimulation(settings);

            ToroidalAssert.PointsAreSeparated(Anchors(sky), sky.Bounds.HorizontalSize, settings.MinSeparation);
        }

        [Test]
        public void CoverageAddsCloudsWithoutReshapingExistingOnes()
        {
            var settings = TestSkySettings.Create();
            settings.Coverage = 0f;
            var sky = new CloudSkySimulation(settings);
            Assert.That(sky.Clouds, Is.Empty);

            settings.Coverage = 0.5f;
            sky.Generate(settings);
            var sparse = sky.Clouds.Select(cloud => (cloud.AnchorPosition, cloud.FootprintRadius)).ToArray();

            settings.Coverage = 1f;
            sky.Generate(settings);
            var full = sky.Clouds.Select(cloud => (cloud.AnchorPosition, cloud.FootprintRadius)).ToArray();

            Assert.That(sparse, Is.Not.Empty);
            Assert.That(full.Length, Is.GreaterThan(sparse.Length));
            Assert.That(sparse, Is.SubsetOf(full));
        }

        [Test]
        public void CloudCountRespectsTheCap()
        {
            var settings = TestSkySettings.Create();
            settings.Coverage = 1f;
            settings.MaxCloudCount = 7;

            Assert.That(new CloudSkySimulation(settings).Clouds.Count, Is.EqualTo(7));
        }

        [Test]
        public void HostileSettingsAreClamped()
        {
            var sky = new CloudSkySimulation(new CloudSkySettings());
            sky.Tick(1f);

            var settings = TestSkySettings.Create();
            settings.MinSeparation = -5f;
            settings.Coverage = 9f;
            settings.PuffCountMin = 40;
            settings.PuffCountMax = -1;
            settings.MaxCloudCount = int.MaxValue;
            var valid = settings.Validated();

            Assert.That(valid.MinSeparation, Is.EqualTo(10f));
            Assert.That(valid.Coverage, Is.EqualTo(1f));
            Assert.That(valid.PuffCountMax, Is.GreaterThanOrEqualTo(valid.PuffCountMin));
            Assert.That(valid.MaxCloudCount, Is.EqualTo(512));
        }

        private static Vector2[] Anchors(CloudSkySimulation sky) =>
            sky.Clouds.Select(cloud => cloud.AnchorPosition).ToArray();
    }
}
