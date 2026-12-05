using AudioScripts;
using UnityEngine;
using UnityEngine.UI;

namespace UI_Scripts
{
    public class SettingsManager : MonoBehaviour
    {
        public Slider globalVolumeSlider;
        public Slider musicVolumeSlider;
        public Toggle fullscreenToggle;

        //sets sliders and toggle to saved values (PlayerPrefs) BEFORe adding listeners
        //otherwies setting values would trigger listeners and resave everything pointlessly
        void Start()
        {
            globalVolumeSlider.value = PlayerPrefs.GetFloat("GlobalVolume", 1f);
            musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
            fullscreenToggle.isOn = Screen.fullScreen;

            globalVolumeSlider.onValueChanged.AddListener(SetGlobalVolume);
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
            fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
        }

        //toggles fullscreen on or off
        private void SetFullscreen(bool value)
        {
            Screen.fullScreen = value;
        }

        //saves music volume and applies right away through the music ocntroller, if there is one in scene
        private void SetMusicVolume(float value)
        {
            PlayerPrefs.SetFloat("MusicVolume", value);
            if (MusicController.Instance != null)
            {
                MusicController.Instance.SetVolume(value);
            }
        }

        //saves global volume and applies it to the audio listener, which every sound in game goes through
        private void SetGlobalVolume(float value)
        {
            PlayerPrefs.SetFloat("GlobalVolume", value);
            AudioListener.volume = value;
        }
    }
}