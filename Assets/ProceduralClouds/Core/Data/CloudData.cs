using UnityEngine;

namespace ProceduralClouds.Core.Data
{
    /// <summary>A cloud's fixed blueprint plus its state at the current simulation time.</summary>
    public readonly struct CloudData
    {
        public CloudData(Vector2 anchorPosition, float footprintRadius, int puffStartIndex, int puffCount,
            Vector3 position = default, float fade = 0f)
        {
            AnchorPosition = anchorPosition;
            FootprintRadius = footprintRadius;
            PuffStartIndex = puffStartIndex;
            PuffCount = puffCount;
            Position = position;
            Fade = fade;
        }

        /// <summary>Horizontal spawn point in [0, bounds size], before wind drift.</summary>
        public Vector2 AnchorPosition { get; }

        /// <summary>Horizontal reach of the outermost puff from the cloud position.</summary>
        public float FootprintRadius { get; }

        /// <summary>First entry of this cloud in the simulation's shared puff list.</summary>
        public int PuffStartIndex { get; }

        public int PuffCount { get; }

        /// <summary>Current world position on the condensation plane.</summary>
        public Vector3 Position { get; }

        /// <summary>0 at the sky border (invisible), 1 well inside.</summary>
        public float Fade { get; }

        public CloudData WithMotion(Vector3 position, float fade) =>
            new CloudData(AnchorPosition, FootprintRadius, PuffStartIndex, PuffCount, position, fade);
    }
}
