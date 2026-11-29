using UnityEngine;

namespace ProceduralClouds.Core.Data
{
    /// <summary>The single wind shared by the whole sky, in horizontal (X, Z) coordinates.</summary>
    public readonly struct WindState
    {
        public WindState(Vector2 velocity, Vector2 offset)
        {
            Velocity = velocity;
            Offset = offset;
        }

        /// <summary>World units per second.</summary>
        public Vector2 Velocity { get; }

        /// <summary>Accumulated drift, wrapped to the sky size.</summary>
        public Vector2 Offset { get; }
    }
}
