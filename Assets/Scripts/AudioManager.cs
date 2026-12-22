using System;
using UnityEngine;

namespace FloppyBird
{
    /// <summary>
    /// Central audio hub: plays all sound effects through one AudioSource and the looping
    /// background music through another. Sound and music can be switched off independently
    /// and those choices are remembered between sessions with PlayerPrefs.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Header("Sources")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource musicSource;

        [Header("Clips")]
        [SerializeField] private AudioClip wingClip;
        [SerializeField] private AudioClip pointClip;
        [SerializeField] private AudioClip hitClip;
        [SerializeField] private AudioClip gameOverClip;
        [SerializeField] private AudioClip countdownClip;
        [SerializeField] private AudioClip goClip;
        [SerializeField] private AudioClip musicClip;

        [Header("Volume")]
        [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.85f;
        [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.38f;

        [Header("Preferences")]
        [SerializeField] private string soundPrefKey = "SoundEnabled";
        [SerializeField] private string musicPrefKey = "MusicEnabled";

        private bool _soundEnabled = true;
        private bool _musicEnabled = true;

        /// <summary>True when sound effects are allowed to play.</summary>
        public bool SoundEnabled => _soundEnabled;

        /// <summary>True when background music is allowed to play.</summary>
        public bool MusicEnabled => _musicEnabled;

        /// <summary>Raised whenever the sound or music toggle changes: (soundEnabled, musicEnabled).</summary>
        public event Action<bool, bool> SettingsChanged;

        private void Awake()
        {
            // Default to "on" the very first time the game runs (PlayerPrefs returns the default value).
            _soundEnabled = PlayerPrefs.GetInt(soundPrefKey, 1) == 1;
            _musicEnabled = PlayerPrefs.GetInt(musicPrefKey, 1) == 1;

            if (sfxSource != null)
            {
                sfxSource.playOnAwake = false;
                sfxSource.loop = false;
                sfxSource.volume = sfxVolume;
                sfxSource.spatialBlend = 0f; // 2D sound, no positional falloff
            }

            if (musicSource != null)
            {
                musicSource.playOnAwake = false;
                musicSource.loop = true;
                musicSource.volume = musicVolume;
                musicSource.spatialBlend = 0f;
                musicSource.clip = musicClip;
            }
        }

        private void Start()
        {
            // Start the music right away if it is enabled.
            if (_musicEnabled)
            {
                StartMusic();
            }
        }

        // ------------------------------------------------------------------
        // Toggles
        // ------------------------------------------------------------------

        /// <summary>Flips sound effects on/off, saves the choice and notifies listeners.</summary>
        public void ToggleSound()
        {
            SetSoundEnabled(!_soundEnabled, true);
        }

        /// <summary>Flips the music on/off, saves the choice and notifies listeners.</summary>
        public void ToggleMusic()
        {
            SetMusicEnabled(!_musicEnabled);
        }

        /// <summary>Sets sound effects on/off explicitly.</summary>
        public void SetSoundEnabled(bool enabled, bool playConfirmSound = false)
        {
            _soundEnabled = enabled;
            PlayerPrefs.SetInt(soundPrefKey, enabled ? 1 : 0);
            PlayerPrefs.Save();

            if (!enabled && sfxSource != null)
            {
                sfxSource.Stop();
            }
            else if (enabled && playConfirmSound)
            {
                // A tiny "ding" confirms that sound is back on.
                PlayClip(pointClip, 1f);
            }

            SettingsChanged?.Invoke(_soundEnabled, _musicEnabled);
        }

        /// <summary>Sets background music on/off explicitly and starts/stops the AudioSource.</summary>
        public void SetMusicEnabled(bool enabled)
        {
            _musicEnabled = enabled;
            PlayerPrefs.SetInt(musicPrefKey, enabled ? 1 : 0);
            PlayerPrefs.Save();

            if (enabled)
            {
                StartMusic();
            }
            else
            {
                StopMusic();
            }

            SettingsChanged?.Invoke(_soundEnabled, _musicEnabled);
        }

        // ------------------------------------------------------------------
        // Music
        // ------------------------------------------------------------------

        /// <summary>Starts the looping music track from the beginning (ignored when music is off).</summary>
        public void StartMusic()
        {
            if (!_musicEnabled || musicSource == null || musicClip == null)
            {
                return;
            }

            musicSource.clip = musicClip;
            musicSource.loop = true;
            musicSource.volume = musicVolume;

            if (!musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }

        /// <summary>Stops the music.</summary>
        public void StopMusic()
        {
            if (musicSource != null && musicSource.isPlaying)
            {
                musicSource.Stop();
            }
        }

        // ------------------------------------------------------------------
        // Sound effects
        // ------------------------------------------------------------------

        /// <summary>Wing flap whoosh.</summary>
        public void PlayFlap() => PlayClip(wingClip, 0.9f);

        /// <summary>Score ding when passing a pipe.</summary>
        public void PlayPoint() => PlayClip(pointClip, 0.9f);

        /// <summary>Crunch when hitting a pipe or the ground.</summary>
        public void PlayHit() => PlayClip(hitClip, 1f);

        /// <summary>Sad descending tune played right after a crash.</summary>
        public void PlayGameOver() => PlayClip(gameOverClip, 0.95f);

        /// <summary>Short tick for the 3-2-1 countdown.</summary>
        public void PlayCountdown() => PlayClip(countdownClip, 0.85f);

        /// <summary>Happy chime for "GO!".</summary>
        public void PlayGo() => PlayClip(goClip, 0.9f);

        /// <summary>Plays any clip once at the given volume, as long as sound is enabled.</summary>
        private void PlayClip(AudioClip clip, float volumeScale)
        {
            if (!_soundEnabled || clip == null || sfxSource == null)
            {
                return;
            }

            sfxSource.PlayOneShot(clip, Mathf.Clamp01(sfxVolume * volumeScale));
        }
    }
}
