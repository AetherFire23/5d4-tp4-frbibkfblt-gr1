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

        //waits for keypress to do anything. if keypressed, starts the game, then prevents registering any other
        //key or mouse click activations (which would cause multiple start game calls)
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


        //make sure there is no music on the lore screen
        void OnEnable()
        {
            readyTime = Time.unscaledTime + inputDelay;
            if (MusicController.Instance != null) MusicController.Instance.Play(null);
        }
    }
}