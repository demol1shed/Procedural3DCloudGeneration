using NUnit.Framework;
using ProceduralClouds.Core.Math;

namespace ProceduralClouds.Tests.EditMode
{
    public sealed class DeterministicRngTests
    {
        [Test]
        public void SeedZeroMatchesSplitMix64ReferenceSequence()
        {
            var rng = new DeterministicRng(0);

            // Upper halves of the published SplitMix64 outputs for state 0.
            Assert.That(rng.NextUInt(), Is.EqualTo(0xE220A839u));
            Assert.That(rng.NextUInt(), Is.EqualTo(0x6E789E6Au));
            Assert.That(rng.NextUInt(), Is.EqualTo(0x06C45D18u));
        }

        [Test]
        public void DifferentSeedsAndIndicesDiverge()
        {
            Assert.That(new DeterministicRng(1).NextUInt(), Is.Not.EqualTo(new DeterministicRng(2).NextUInt()));
            Assert.That(DeterministicRng.Hash(1, 0), Is.Not.EqualTo(DeterministicRng.Hash(1, 1)));
            Assert.That(DeterministicRng.Hash(1, 0), Is.Not.EqualTo(DeterministicRng.Hash(0, 1)));
        }

        [Test]
        public void RangesStayInsideTheirLimits()
        {
            var rng = new DeterministicRng(-12345);
            var seen = new bool[6];

            for (var i = 0; i < 10000; i++)
            {
                Assert.That(rng.NextFloat01(), Is.GreaterThanOrEqualTo(0f).And.LessThan(1f));
                Assert.That(rng.Range(-3f, 7f), Is.InRange(-3f, 7f));
                var integer = rng.Range(5, 11);
                Assert.That(integer, Is.InRange(5, 10));
                seen[integer - 5] = true;
            }

            Assert.That(seen, Is.All.True);
        }
    }
}
