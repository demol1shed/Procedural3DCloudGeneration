using ProceduralClouds.Core.Simulation;
using ProceduralClouds.Runtime.Controllers;
using UnityEditor;
using UnityEngine;

namespace ProceduralClouds.Editor.Inspectors
{
    /// <summary>Scene View preview of the simulated sky: bounds, condensation plane, wind and puffs.</summary>
    internal static class SkyBoundsGizmo
    {
        private const float WindArrowSizeRatio = 0.15f;

        private static readonly Color BoundsColor = new Color(0.4f, 0.7f, 1f, 0.5f);
        private static readonly Color CondensationColor = new Color(1f, 0.65f, 0.2f, 0.9f);
        private static readonly Color WindColor = new Color(0.3f, 1f, 0.5f, 1f);
        private static readonly Color PuffColor = Color.white;

        [DrawGizmo(GizmoType.Selected | GizmoType.NonSelected)]
        private static void DrawSky(CloudSkyController controller, GizmoType gizmoType)
        {
            var sky = controller.Simulation;
            if (sky == null)
            {
                return;
            }

            DrawBounds(sky);
            DrawWind(sky);
            DrawPuffs(sky);

            // No transform moves while the sky drifts, so ask for the next frame explicitly.
            if (EditorApplication.isPlaying && !EditorApplication.isPaused)
            {
                SceneView.RepaintAll();
            }
        }

        private static void DrawBounds(CloudSkySimulation sky)
        {
            var bounds = sky.Bounds;
            Gizmos.color = BoundsColor;
            Gizmos.DrawWireCube(bounds.Center, bounds.Size);

            Gizmos.color = CondensationColor;
            Gizmos.DrawWireCube(new Vector3(0f, bounds.CondensationBaseAltitude, 0f),
                new Vector3(bounds.Size.x, 0f, bounds.Size.z));
        }

        private static void DrawWind(CloudSkySimulation sky)
        {
            var velocity = sky.Wind.Velocity;
            if (velocity == Vector2.zero)
            {
                return;
            }

            var size = sky.Bounds.HorizontalSize;
            Handles.color = WindColor;
            Handles.ArrowHandleCap(0, sky.Bounds.Center,
                Quaternion.LookRotation(new Vector3(velocity.x, 0f, velocity.y)),
                Mathf.Min(size.x, size.y) * WindArrowSizeRatio, EventType.Repaint);
        }

        private static void DrawPuffs(CloudSkySimulation sky)
        {
            for (var i = 0; i < sky.Clouds.Count; i++)
            {
                var cloud = sky.Clouds[i];
                var color = PuffColor;
                color.a = cloud.Fade;
                Gizmos.color = color;

                for (var p = 0; p < cloud.PuffCount; p++)
                {
                    var puff = sky.Puffs[cloud.PuffStartIndex + p];
                    Gizmos.DrawWireSphere(cloud.Position + puff.LocalOffset, puff.Radius);
                }
            }
        }
    }
}
