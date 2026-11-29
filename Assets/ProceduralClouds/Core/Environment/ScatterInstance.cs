using UnityEngine;

namespace ProceduralClouds.Core.Environment
{
    /// <summary>One tree or rock placed on the terrain.</summary>
    public readonly struct ScatterInstance
    {
        public ScatterInstance(Vector3 position, float yawDegrees, float scale, int variantSeed)
        {
            Position = position;
            YawDegrees = yawDegrees;
            Scale = scale;
            VariantSeed = variantSeed;
        }

        /// <summary>Point on the terrain surface the object stands on.</summary>
        public Vector3 Position { get; }

        public float YawDegrees { get; }

        /// <summary>World units: the height of a tree, the radius of a rock.</summary>
        public float Scale { get; }

        /// <summary>Drives the shape differences between instances.</summary>
        public int VariantSeed { get; }
    }
}
