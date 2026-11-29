using UnityEngine;

namespace ProceduralClouds.Core.Data
{
    /// <summary>The box clouds live in: centred on the world origin, standing on the condensation plane.</summary>
    public readonly struct SkyBounds
    {
        public SkyBounds(Vector3 size, float condensationBaseAltitude)
        {
            Size = size;
            CondensationBaseAltitude = condensationBaseAltitude;
        }

        /// <summary>Width (X), height (Y) and depth (Z).</summary>
        public Vector3 Size { get; }

        /// <summary>World height of the flat cloud bottoms.</summary>
        public float CondensationBaseAltitude { get; }

        /// <summary>Width and depth, the area clouds are placed in and wrap around.</summary>
        public Vector2 HorizontalSize => new Vector2(Size.x, Size.z);

        public Vector3 Center => new Vector3(0f, CondensationBaseAltitude + Size.y * 0.5f, 0f);

        /// <summary>Maps a point in [0, HorizontalSize] to world space on the condensation plane.</summary>
        public Vector3 ToWorld(Vector2 horizontalPosition) => new Vector3(
            horizontalPosition.x - Size.x * 0.5f,
            CondensationBaseAltitude,
            horizontalPosition.y - Size.z * 0.5f);
    }
}
