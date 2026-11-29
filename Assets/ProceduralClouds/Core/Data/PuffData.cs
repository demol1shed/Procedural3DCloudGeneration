using UnityEngine;

namespace ProceduralClouds.Core.Data
{
    /// <summary>One sphere of a cloud cluster.</summary>
    public readonly struct PuffData
    {
        public PuffData(Vector3 localOffset, float radius)
        {
            LocalOffset = localOffset;
            Radius = radius;
        }

        /// <summary>Centre relative to the cloud position, which lies on the condensation plane.</summary>
        public Vector3 LocalOffset { get; }

        public float Radius { get; }
    }
}
