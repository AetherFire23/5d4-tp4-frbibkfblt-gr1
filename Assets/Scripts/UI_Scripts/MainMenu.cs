using UnityEngine;
using UnityEngine.UI;

namespace UI_Scripts
{
    public class MainMenu : MonoBehaviour
    {
        public GameObject continueButton;
        public GameObject settingsPanel;
        public GameObject mainPanel;
        public GameObject loadPanel;
        public Button loadButton;
        public GameObject lorePanel;

        void Start()
        {
            continueButton.SetActive(SaveMenu.MostRecentSave() != null);
            loadButton.interactable = SaveMenu.AnySaveExists();
            mainPanel.SetActive(true);
            settingsPanel.SetActive(false);
            loadPanel.SetActive(false);
            lorePanel.SetActive(false);
        }

        public void Continue()
        {
            GameManager.Instance.StartGame();
            SceneLoadedListener.loadFromSave = true;
            SceneLoadedListener.saveName = SaveMenu.MostRecentSave();
        }

        public void NewGame()
        {
            SceneLoadedListener.loadFromSave = false;
            StartCoroutine(FadeHelper.SwitchPanels(mainPanel, lorePanel));
        }

        public void OpenSettings()
        {
            StartCoroutine(FadeHelper.SwitchPanels(mainPanel, settingsPanel));
        }

        public void CloseSettings()
        {
            StartCoroutine(FadeHelper.SwitchPanels(settingsPanel, mainPanel));
        }

        public void OpenLoad()
        {
            StartCoroutine(FadeHelper.SwitchPanels(mainPanel, loadPanel));
        }


        public void Quit()
        {
            GameManager.Instance.ExitApp();
        }
    }
}