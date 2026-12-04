using AudioScripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UI_Scripts
{
    public class LoreScreen : MonoBehaviour
    {
        public float inputDelay = 1f;

        float readyTime;
        bool started;

        void Update()
        {
            if (started || Time.unscaledTime < readyTime) return;

            bool pressed = Keyboard.current.anyKey.wasPressedThisFrame
                           || Mouse.current.leftButton.wasPressedThisFrame
                           || Mouse.current.rightButton.wasPressedThisFrame;
            if (!pressed) return;

            started = true;
            GameManager.Instance.StartGame();
        }

        void OnEnable()
        {
            readyTime = Time.unscaledTime + inputDelay;
            if (MusicController.Instance != null) MusicController.Instance.Play(null);
        }
    }
}