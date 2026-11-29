using UnityEngine;

namespace ProceduralClouds.Rendering
{
    /// <summary>Releases objects created at runtime.</summary>
    internal static class ProceduralResource
    {
        public static void Release(Object target)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(target);
            }
            else
            {
                Object.DestroyImmediate(target);
            }
        }
    }
}
