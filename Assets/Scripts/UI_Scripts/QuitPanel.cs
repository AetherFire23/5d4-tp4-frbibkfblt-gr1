using UnityEngine;

namespace UI_Scripts
{
    public class QuitPanel : MonoBehaviour
    {
        public GameObject panel;
        public GameObject returnPanel;

        //opens the quit panel, fading out the source panel
        public void Open()
        {
            StartCoroutine(FadeHelper.SwitchPanels(returnPanel, panel));
        }


        //opens the return panel, fading out the quit panel
        public void Close()
        {
            StartCoroutine(FadeHelper.SwitchPanels(panel, returnPanel));
        }

        //initiates a scene transition to the mainmenu scene
        public void GoToMenu()
        {
            GameManager.Instance.GoToMenu();
        }

        //calls to close the game
        public void Quit()
        {
            GameManager.Instance.ExitApp();
        }
    }
}