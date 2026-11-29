using System.Collections.Generic;
using NUnit.Framework;
using ProceduralClouds.Core.Math;
using UnityEngine;

namespace ProceduralClouds.Tests.EditMode
{
    public sealed class PoissonSamplerTests
    {
        [TestCase(1000f, 1000f, 100f)]
        [TestCase(730f, 410f, 57f)]
        [TestCase(100f, 100f, 45f)]
        [TestCase(100f, 100f, 500f)]
        public void PointsStayInsideAndSeparatedAcrossEdges(float width, float depth, float minSeparation)
        {
            var sampler = new PoissonSampler();
            var points = new List<Vector2>();

            for (var seed = 0; seed < 20; seed++)
            {
                var rng = new DeterministicRng(seed);
                sampler.Sample(width, depth, minSeparation, ref rng, points);

                Assert.That(points, Is.Not.Empty);
                foreach (var point in points)
                {
                    Assert.That(point.x, Is.InRange(0f, width));
                    Assert.That(point.y, Is.InRange(0f, depth));
                }

                ToroidalAssert.PointsAreSeparated(points, new Vector2(width, depth), minSeparation);
            }
        }

        [Test]
        public void FillsTheArea()
        {
            var points = new List<Vector2>();
            var rng = new DeterministicRng(11);
            new PoissonSampler().Sample(1000f, 1000f, 100f, ref rng, points);

            // A saturated Poisson-disc set holds roughly 0.6-0.7 points per separation squared.
            Assert.That(points.Count, Is.InRange(55, 115));
        }

        [Test]
        public void ReusedSamplerRepeatsItsResult()
        {
            var sampler = new PoissonSampler();
            var first = new List<Vector2>();
            var second = new List<Vector2>();

            var rng = new DeterministicRng(4);
            sampler.Sample(800f, 600f, 40f, ref rng, first);

            rng = new DeterministicRng(8);
            sampler.Sample(300f, 300f, 90f, ref rng, second);

            rng = new DeterministicRng(4);
            sampler.Sample(800f, 600f, 40f, ref rng, second);

            Assert.That(second, Is.EqualTo(first));
        }
    }
}
