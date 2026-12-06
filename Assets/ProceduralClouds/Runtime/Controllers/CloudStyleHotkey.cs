using UnityEngine;
using UnityEngine.InputSystem;
using ProceduralClouds.Runtime.Config;

namespace ProceduralClouds.Runtime.Controllers
{
    /// <summary>Cycles the sky through a list of style presets whenever a key is pressed in Play Mode.</summary>
    public sealed class CloudStyleHotkey : MonoBehaviour
    {
        [Tooltip("Sky whose style is switched.")]
        [SerializeField] private CloudSkyController controller = null;

        [Tooltip("Styles to cycle through, in order. The sky starts on whichever one it already shows.")]
        [SerializeField] private CloudStyleProfile[] presets = new CloudStyleProfile[0];

        [Tooltip("Key that selects the next preset.")]
        [SerializeField] private Key switchKey = Key.T;

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || !keyboard[switchKey].wasPressedThisFrame)
            {
                return;
            }

            SwitchToNextPreset();
        }

        /// <summary>Selects the preset after the one currently shown, wrapping around.</summary>
        public void SwitchToNextPreset()
        {
            if (controller == null || presets.Length == 0)
            {
                return;
            }

            var next = (System.Array.IndexOf(presets, controller.Style) + 1) % presets.Length;
            controller.Style = presets[next];
        }
    }
}
