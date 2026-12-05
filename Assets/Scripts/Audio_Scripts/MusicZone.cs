using UnityEngine;
using UnityEngine.Audio;

namespace AudioScripts
{
    public class MusicZone : MonoBehaviour
    {
        public AudioResource music;

        //when the bird enters the zone, switches the music to this zone's track. ignores anything that isn't the bird
        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<NoclipPlayerController>() == null) return;
            if (MusicController.Instance == null) return;

            MusicController.Instance.Play(music);
        }
    }
}