using NUnit.Framework;
using ProceduralClouds.Core.Math;

namespace ProceduralClouds.Tests.EditMode
{
    public sealed class NoiseFieldTests
    {
        private const int PeriodX = 4;
        private const int PeriodZ = 3;
        private const int Octaves = 4;

        [Test]
        public void SameSeedGivesSameField()
        {
            var first = new NoiseField(7);
            var second = new NoiseField(99);
            second.Reseed(7);

            for (var i = 0; i < 200; i++)
            {
                var t = i * 0.137f;
                Assert.That(Fbm(second, t, t * 0.7f), Is.EqualTo(Fbm(first, t, t * 0.7f)));
            }
        }

        [Test]
        public void DifferentSeedsGiveDifferentFields()
        {
            var first = new NoiseField(1);
            var second = new NoiseField(2);
            var differences = 0;

            for (var i = 0; i < 100; i++)
            {
                var t = 0.31f + i * 0.137f;
                differences += Fbm(first, t, t) != Fbm(second, t, t) ? 1 : 0;
            }

            Assert.That(differences, Is.GreaterThan(50));
        }

        [Test]
        public void OutputStaysInUnitRangeAndVaries()
        {
            var noise = new NoiseField(3);
            var min = 1f;
            var max = 0f;

            for (var x = 0; x < 80; x++)
            {
                for (var z = 0; z < 60; z++)
                {
                    var value = Fbm(noise, x * 0.05f, z * 0.05f);
                    Assert.That(value, Is.InRange(0f, 1f));
                    min = value < min ? value : min;
                    max = value > max ? value : max;
                }
            }

            Assert.That(max - min, Is.GreaterThan(0.5f));
        }

        [Test]
        public void FieldRepeatsAcrossItsPeriod()
        {
            var noise = new NoiseField(5);

            // Sixteenths are exact in binary, so adding the period introduces no rounding.
            for (var i = -40; i < 40; i++)
            {
                var x = i / 16f;
                var z = i * 3 / 16f;
                var expected = Fbm(noise, x, z);

                Assert.That(Fbm(noise, x + PeriodX, z), Is.EqualTo(expected).Within(1e-5f));
                Assert.That(Fbm(noise, x, z + PeriodZ), Is.EqualTo(expected).Within(1e-5f));
            }
        }

        private static float Fbm(NoiseField noise, float x, float z) =>
            noise.Fbm(x, 0.5f, z, PeriodX, PeriodZ, Octaves);
    }
}
