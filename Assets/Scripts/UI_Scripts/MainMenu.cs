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

        //on load, shows continue only if save exists, greys out load if no save at all
        //shows main panel hides every other one by default
        void Start()
        {
            continueButton.SetActive(SaveMenu.MostRecentSave() != null);
            loadButton.interactable = SaveMenu.AnySaveExists();
            mainPanel.SetActive(true);
            settingsPanel.SetActive(false);
            loadPanel.SetActive(false);
            lorePanel.SetActive(false);
        }

        //Starts the game manager's work and tells the sceneload listner to grab the most recent save
        public void Continue()
        {
            GameManager.Instance.StartGame();
            SceneLoadedListener.loadFromSave = true;
            SceneLoadedListener.saveName = SaveMenu.MostRecentSave();
        }

        //Turns off the main menu panel to show the lore & instructions panel
        public void NewGame()
        {
            SceneLoadedListener.loadFromSave = false;
            StartCoroutine(FadeHelper.SwitchPanels(mainPanel, lorePanel));
        }

        //Turns off the main panel to show the settings panel
        public void OpenSettings()
        {
            StartCoroutine(FadeHelper.SwitchPanels(mainPanel, settingsPanel));
        }

        //Turns off the settings panel and activates the parent main panel
        public void CloseSettings()
        {
            StartCoroutine(FadeHelper.SwitchPanels(settingsPanel, mainPanel));
        }

        //Turns off the main panel to display the load save panel
        public void OpenLoad()
        {
            StartCoroutine(FadeHelper.SwitchPanels(mainPanel, loadPanel));
        }

        //Closes the game
        public void Quit()
        {
            GameManager.Instance.ExitApp();
        }
    }
}