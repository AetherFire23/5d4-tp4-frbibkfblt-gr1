using UnityEngine;
using UnityEngine.Audio;

namespace AudioScripts
{
    public class SceneMusic : MonoBehaviour
    {
        public AudioResource music;

        //when the scene starts, asks the music controller to switch to this scene's music
        void Start()
        {
            if (MusicController.Instance != null)
            {
                MusicController.Instance.Play(music);
            }
        }
    }
}