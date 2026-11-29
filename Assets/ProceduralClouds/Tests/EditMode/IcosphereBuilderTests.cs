using NUnit.Framework;
using ProceduralClouds.Rendering.LowPoly;
using UnityEngine;

namespace ProceduralClouds.Tests.EditMode
{
    public sealed class IcosphereBuilderTests
    {
        [TestCase(0, 12, 20)]
        [TestCase(1, 42, 80)]
        [TestCase(2, 162, 320)]
        public void SubdivisionGivesAClosedOutwardFacingUnitSphere(int subdivisions, int vertices, int faces)
        {
            var sphere = IcosphereBuilder.Build(subdivisions);

            Assert.That(sphere.Directions.Count, Is.EqualTo(vertices));
            Assert.That(sphere.Triangles.Count, Is.EqualTo(faces * 3));

            foreach (var direction in sphere.Directions)
            {
                Assert.That(direction.magnitude, Is.EqualTo(1f).Within(1e-5f));
            }

            for (var i = 0; i < sphere.Triangles.Count; i += 3)
            {
                var a = sphere.Directions[sphere.Triangles[i]];
                var b = sphere.Directions[sphere.Triangles[i + 1]];
                var c = sphere.Directions[sphere.Triangles[i + 2]];
                var normal = Vector3.Cross(b - a, c - a);

                // Positive means the face is neither degenerate nor wound inwards.
                Assert.That(Vector3.Dot(normal, a + b + c), Is.GreaterThan(1e-3f), $"face {i / 3}");
            }
        }
    }
}
