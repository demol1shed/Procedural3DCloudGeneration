using System;
using System.Linq;
using NUnit.Framework;

namespace ProceduralClouds.Tests.EditMode
{
    /// <summary>Phase 0 check that the assembly definitions compile and the Test Runner finds them.</summary>
    public sealed class BootstrapSmokeTest
    {
        [TestCase("ProceduralClouds.Core")]
        [TestCase("ProceduralClouds.Rendering")]
        public void AssemblyIsLoaded(string assemblyName)
        {
            var isLoaded = AppDomain.CurrentDomain.GetAssemblies().Any(a => a.GetName().Name == assemblyName);

            Assert.That(isLoaded, Is.True, assemblyName);
        }
    }
}
