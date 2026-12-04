using UnityEngine;
using UnityEngine.InputSystem;

namespace UI_Scripts
{
    public class PauseMenu : MonoBehaviour
    {
        public GameObject pauseRoot;
        public GameObject pausePanel;
        public GameObject settingsPanel;
        public GameObject quitPanel;
        public NoclipPlayerController player;
        public GameObject savePanel;
        public GameObject loadPanel;

        void Update()
        {
            if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

            GameState state = GameManager.Instance.State;

            if (state == GameState.Playing) Pause();
            else if (state != GameState.Paused) return;
            else if (settingsPanel.activeSelf) SwitchUIPanels(settingsPanel, pausePanel);
            else if (quitPanel.activeSelf) SwitchUIPanels(quitPanel, pausePanel);
            else if (savePanel.activeSelf) SwitchUIPanels(savePanel, pausePanel);
            else if (loadPanel.activeSelf) SwitchUIPanels(loadPanel, pausePanel);
            else Resume();
        }

        void OnEnable()
        {
            GameManager.Instance.OnStateChanged += OnStateChanged;
        }

        void OnDisable()
        {
            GameManager.Instance.OnStateChanged -= OnStateChanged;
        }

        void OnStateChanged(GameState state)
        {
            //kills a panel fade still running from before
            StopAllCoroutines();
            player.enabled = state == GameState.Playing;
            pauseRoot.SetActive(state == GameState.Paused);

            if (state != GameState.Paused) return;

            CanvasGroup pauseGroup = pausePanel.GetComponent<CanvasGroup>();
            pauseGroup.alpha = 1f;
            pauseGroup.interactable = true;

            pausePanel.SetActive(true);
            settingsPanel.SetActive(false);
            quitPanel.SetActive(false);
            savePanel.SetActive(false);
            loadPanel.SetActive(false);
        }

        public void Resume()
        {
            GameManager.Instance.Resume();
        }

        public void Pause()
        {
            GameManager.Instance.Pause();
        }

        // ReSharper disable Unity.PerformanceAnalysis
        public void SwitchUIPanels(GameObject sourcePanel, GameObject targetPanel)
        {
            StartCoroutine(FadeHelper.SwitchPanels(sourcePanel, targetPanel));
        }

        public void SaveGame()
        {
            //the save panel can get all food data and register it in the Persistance Singleton before saving to file
            SwitchUIPanels(pausePanel, savePanel);
        }

        public void OpenLoad()
        {
            SwitchUIPanels(pausePanel, loadPanel);
        }

        public void OpenSettings()
        {
            SwitchUIPanels(pausePanel, settingsPanel);
        }

        public void CloseSettings()
        {
            SwitchUIPanels(settingsPanel, pausePanel);
        }
    }
}