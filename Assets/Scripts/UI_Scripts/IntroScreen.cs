using System.Collections;
using UnityEngine;

namespace UI_Scripts
{
    public class IntroScreen : MonoBehaviour
    {
        public float displayTime = 3f;

        //after loading the introscene, immediately start the countdown before transitioning to mainmenu scene
        IEnumerator Start()
        {
            yield return new WaitForSeconds(displayTime);
            GameManager.Instance.GoToMenu();
        }
    }
}