using UnityEngine;

namespace PilotSimulator.Audio {
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public sealed class RadioAudioController : MonoBehaviour {
        [SerializeField] private RadioCueLibrary library;
        [SerializeField] private AudioSource radioSource;
        [SerializeField, Range(0f, 1f)] private float volume = 1f;
        [SerializeField] private bool stopCurrentCueBeforePlayback = true;

        public bool IsPlaying {
            get { return radioSource != null && radioSource.isPlaying; }
        }

        private void Awake() {
            if (radioSource == null) radioSource = GetComponent<AudioSource>();
        }

        public bool Play(RadioCueId cueId) {
            if (radioSource == null) {
                Debug.LogWarning("RadioAudioController: no AudioSource is assigned.", this);
                return false;
            }

            if (library == null) {
                Debug.LogWarning("RadioAudioController: no RadioCueLibrary is assigned.", this);
                return false;
            }

            AudioClip clip;
            if (!library.TryGetClip(cueId, out clip) || clip == null) {
                Debug.LogWarning("RadioAudioController: audio cue is missing: " + cueId, this);
                return false;
            }

            if (stopCurrentCueBeforePlayback) radioSource.Stop();
            radioSource.clip = clip;
            radioSource.volume = Mathf.Clamp01(volume);
            radioSource.Play();
            return true;
        }

        public void Stop() {
            if (radioSource != null) radioSource.Stop();
        }

        public void SetVolume(float nextVolume) {
            volume = Mathf.Clamp01(nextVolume);
            if (radioSource != null) radioSource.volume = volume;
        }
    }
}
