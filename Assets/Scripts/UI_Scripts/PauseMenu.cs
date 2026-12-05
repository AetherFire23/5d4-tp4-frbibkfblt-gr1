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

        //tracks if the escape key was activated. if so, refer to the current state of the pause menu.
        //based on the state, we know what is active and therefore know where to transition back from that active UI
        //ex : which parent to load using the fading SwitchUIPanels method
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

        //subscribe pauseMenu to gamemanager<s onstateChanged event
        void OnEnable()
        {
            GameManager.Instance.OnStateChanged += OnStateChanged;
        }

        //unsubscribe pauseMenu to gamemanager<s onstateChanged event
        void OnDisable()
        {
            GameManager.Instance.OnStateChanged -= OnStateChanged;
        }

        //event which is called every time the state changes. arg is the new state.
        //stop leftover fades, turn on or off player controls per the current gameState
        //if state is paused, shows the pausePanel and its immediate, relevant children
        //and by default, makes all other save Panels inactive as a precaution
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

        //remove the pause state
        public void Resume()
        {
            GameManager.Instance.Resume();
        }

        //activate the pause state
        public void Pause()
        {
            GameManager.Instance.Pause();
        }

        //shortcut to fadeHelper's SwitchPanels, public so the buttons can call it. fades out the source panel, fades in
        //the target
        // ReSharper disable Unity.PerformanceAnalysis
        public void SwitchUIPanels(GameObject sourcePanel, GameObject targetPanel)
        {
            StartCoroutine(FadeHelper.SwitchPanels(sourcePanel, targetPanel));
        }

        //opens t he save panel and closes the pause panel. the actual saving happens in save panel
        public void SaveGame()
        {
            //the save panel can get all food data and register it in the Persistance Singleton before saving to file
            SwitchUIPanels(pausePanel, savePanel);
        }

        //opens the load save panel, closes the previous panel
        public void OpenLoad()
        {
            SwitchUIPanels(pausePanel, loadPanel);
        }

        //opens the settings
        public void OpenSettings()
        {
            SwitchUIPanels(pausePanel, settingsPanel);
        }

        //closes the settings
        public void CloseSettings()
        {
            SwitchUIPanels(settingsPanel, pausePanel);
        }
    }
}