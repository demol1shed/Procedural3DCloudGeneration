using System.Collections.Generic;
using ProceduralClouds.Core.Data;
using UnityEngine;

namespace ProceduralClouds.Rendering
{
    /// <summary>Shape rules every cloud style shares: the highest point and the flat condensation base.</summary>
    internal static class CloudShape
    {
        /// <summary>Height of the highest puff top above the cloud base.</summary>
        public static float FindTop(in CloudData cloud, IReadOnlyList<PuffData> puffs)
        {
            var top = 0f;
            for (var i = 0; i < cloud.PuffCount; i++)
            {
                var puff = puffs[cloud.PuffStartIndex + i];
                top = Mathf.Max(top, puff.LocalOffset.y + puff.Radius);
            }

            return top;
        }

        // Exactly 0 below the base. The cubic leaves 0 with no slope and meets y = x at the smoothing
        // height with slope 1, rounding the rim without lifting any part of the flat bottom.
        public static float FlattenBottom(float height, float smoothingHeight)
        {
            if (height <= 0f)
            {
                return 0f;
            }

            if (height >= smoothingHeight)
            {
                return height;
            }

            var t = height / smoothingHeight;
            return height * t * (2f - t);
        }
    }
}
