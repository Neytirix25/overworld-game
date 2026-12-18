using UnityEngine;
using UnityEngine.InputSystem;

namespace Overworld
{
    /// <summary>
    /// Phone controls: an on-screen joystick and buttons (Input System on-screen controls, built by the
    /// Overworld menu). They show on phones and tablets, turn on auto-aim (there's no cursor), and the game
    /// pauses behind a "turn your phone sideways" prompt while the phone is held upright.
    /// </summary>
    public class TouchControls : MonoBehaviour
    {
        public static bool Active { get; private set; }
        public static bool Portrait { get; private set; }

        public GameObject controlsRoot;
        public GameObject rotatePrompt;
        [Tooltip("Show the touch controls in the Editor too (for testing with the Device Simulator).")]
        public bool showInEditor;

        bool pausedByRotation;

        static bool IsTouchDevice()
        {
            if (Application.isMobilePlatform) return true;
            return Touchscreen.current != null && Mouse.current == null;
        }

        void Update()
        {
            bool touch = showInEditor || IsTouchDevice();
            bool portrait = Screen.height > Screen.width;
            Active = touch;
            Portrait = touch && portrait;

            if (controlsRoot != null && controlsRoot.activeSelf != (touch && !portrait)) controlsRoot.SetActive(touch && !portrait);
            if (rotatePrompt != null && rotatePrompt.activeSelf != Portrait) rotatePrompt.SetActive(Portrait);
            if (GameInput.Instance != null) GameInput.Instance.UseAutoAim = touch;

            if (Portrait && !pausedByRotation) { pausedByRotation = true; Time.timeScale = 0f; }
            else if (!Portrait && pausedByRotation) { pausedByRotation = false; Time.timeScale = 1f; }
        }

        void OnDisable()
        {
            if (pausedByRotation) { pausedByRotation = false; Time.timeScale = 1f; }
        }
    }
}
