using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

namespace AudioScripts
{
    [RequireComponent(typeof(AudioSource))]
    public class MusicController : MonoBehaviour
    {
        public static MusicController Instance;

        public float fadeTime = 1.5f;

        public AudioSource current;
        public AudioSource other;
        public float musicVolume;

        //only one music controller can exist, singleton pattern. if already exist, destroys itself
        //survives scene changes, reads saved volume levels, creates 2nd audio source for soundtrack crossfades
        void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
            AudioListener.volume = PlayerPrefs.GetFloat("GlobalVolume", 1f);

            current = GetComponent<AudioSource>();
            current.volume = PlayerPrefs.GetFloat("MusicVolume", 1f);

            other = gameObject.AddComponent<AudioSource>();
            other.playOnAwake = false;
            other.loop = current.loop;
            other.outputAudioMixerGroup = current.outputAudioMixerGroup;
            other.spatialBlend = current.spatialBlend;
            other.priority = current.priority;
        }

        //called by the music volume slider, applies the new volume to the current track
        public void SetVolume(float value)
        {
            musicVolume = value;
            current.volume = value;
        }

        //switches to new track: swaps two audio sources, starts the new track on the silent one, then crossfades
        //does nothing if that track is already playing. Play(null) fades music to silence. intended in some scenes
        public void Play(AudioResource music)
        {
            if (current.resource == music) return;

            (current, other) = (other, current); //juste pour toi fred


            if (current.resource != music || !current.isPlaying)
            {
                current.resource = music;
                current.volume = 0f;
                if (music != null) current.Play();
            }

            StopAllCoroutines();
            StartCoroutine(Crossfade());
        }

        //over fadeTime, raises the new track's volume and lowers old one's, then stops old one
        //unsacaled time so it works while paused
        IEnumerator Crossfade()
        {
            float inStart = current.volume;
            float outStart = other.volume;

            for (float time = 0f; time < fadeTime; time += Time.unscaledDeltaTime)
            {
                float fadeCoefficient = time / fadeTime;
                current.volume = Mathf.Lerp(inStart, musicVolume, fadeCoefficient);
                other.volume = Mathf.Lerp(outStart, 0f, fadeCoefficient);
                yield return null;
            }

            current.volume = musicVolume;
            other.volume = 0f;
            other.Stop();
        }
    }
}