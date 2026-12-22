using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Scripting.LifecycleManagement;

namespace FloppyBird
{
    /// <summary>
    /// The brain of the game. It owns the game state (MainMenu, Countdown, Playing, Paused, GameOver)
    /// and coordinates the Bird, PipeSpawner, ScoreManager, AudioManager, CameraShake and UIManager.
    ///
    /// None of those systems talk to each other directly - they raise events and the GameManager
    /// decides what should happen next. This makes the flow easy to follow:
    ///
    ///   MainMenu --(Play)--> Countdown --("GO!")--> Playing --(bird hit)--> GameOver
    ///                            ^                     |  ^                    |
    ///                            |                  (Pause)                   |
    ///                            +---------------(Restart)-------------------+
    /// </summary>
    [NoAutoStaticsCleanup] // Instance is cleared manually in OnDestroy when exiting Play mode.
    public class GameManager : MonoBehaviour
    {
        /// <summary>The five possible states of the game.</summary>
        public enum GameState
        {
            MainMenu,
            Countdown,
            Playing,
            Paused,
            GameOver
        }

        [Header("Systems")]
        [SerializeField] private Bird bird;
        [SerializeField] private PipeSpawner pipeSpawner;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private UIManager uiManager;
        [SerializeField] private CameraShake cameraShake;

        [Header("Effects")]
        [Tooltip("Particle system burst at the collision point when the bird crashes.")]
        [SerializeField] private ParticleSystem hitParticles;

        [Header("Timing")]
        [Tooltip("Seconds between each countdown number (3, 2, 1).")]
        [SerializeField] private float countdownStep = 0.62f;

        [Tooltip("Seconds between the crash and the Game Over panel, while the bird falls to the ground.")]
        [SerializeField] private float deathDelay = 0.85f;

        /// <summary>The one and only GameManager in the scene.</summary>
        public static GameManager Instance { get; private set; }

        /// <summary>Current state of the game.</summary>
        public GameState State { get; private set; } = GameState.MainMenu;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Time.timeScale = 1f;
        }

        private void Start()
        {
            // --- Listen to the gameplay systems ---
            if (bird != null)
            {
                bird.Flapped += HandleBirdFlapped;
                bird.Hit += HandleBirdHit;
            }

            if (pipeSpawner != null)
            {
                pipeSpawner.PipePassed += HandlePipePassed;
            }

            // --- Listen to UI requests ---
            if (uiManager != null)
            {
                uiManager.PlayRequested += HandlePlayRequested;
                uiManager.RestartRequested += HandleRestartRequested;
                uiManager.MainMenuRequested += HandleMainMenuRequested;
                uiManager.QuitRequested += QuitGame;
                uiManager.PauseRequested += HandlePauseRequested;
                uiManager.ResumeRequested += HandleResumeRequested;
                uiManager.SoundToggleRequested += HandleSoundToggleRequested;
                uiManager.MusicToggleRequested += HandleMusicToggleRequested;
            }

            if (audioManager != null)
            {
                audioManager.SettingsChanged += HandleAudioSettingsChanged;
            }

            EnterMainMenu(true);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }

            if (bird != null)
            {
                bird.Flapped -= HandleBirdFlapped;
                bird.Hit -= HandleBirdHit;
            }

            if (pipeSpawner != null)
            {
                pipeSpawner.PipePassed -= HandlePipePassed;
            }

            if (uiManager != null)
            {
                uiManager.PlayRequested -= HandlePlayRequested;
                uiManager.RestartRequested -= HandleRestartRequested;
                uiManager.MainMenuRequested -= HandleMainMenuRequested;
                uiManager.QuitRequested -= QuitGame;
                uiManager.PauseRequested -= HandlePauseRequested;
                uiManager.ResumeRequested -= HandleResumeRequested;
                uiManager.SoundToggleRequested -= HandleSoundToggleRequested;
                uiManager.MusicToggleRequested -= HandleMusicToggleRequested;
            }

            if (audioManager != null)
            {
                audioManager.SettingsChanged -= HandleAudioSettingsChanged;
            }
        }

        private void Update()
        {
            // Pause / resume with Esc or P while a round is running.
            if (State != GameState.Playing && State != GameState.Paused)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.escapeKey.wasPressedThisFrame || keyboard.pKey.wasPressedThisFrame)
            {
                TogglePause();
            }
        }

        // ------------------------------------------------------------------
        // State transitions
        // ------------------------------------------------------------------

        /// <summary>Puts the game on the main menu (used at startup and from pause / Game Over).</summary>
        public void EnterMainMenu(bool instant = false)
        {
            StopAllCoroutines();
            Time.timeScale = 1f;
            State = GameState.MainMenu;

            if (hitParticles != null)
            {
                hitParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            if (pipeSpawner != null)
            {
                pipeSpawner.ClearPipes();
            }

            if (scoreManager != null)
            {
                scoreManager.ResetScore();
            }

            if (bird != null)
            {
                bird.ResetBird();
            }

            if (uiManager != null)
            {
                uiManager.ShowMainMenu(scoreManager != null ? scoreManager.HighScore : 0, instant);
                uiManager.RefreshAudio(audioManager != null && audioManager.SoundEnabled,
                    audioManager != null && audioManager.MusicEnabled);
            }

            if (audioManager != null)
            {
                audioManager.StartMusic();
            }
        }

        /// <summary>Resets everything and begins the 3-2-1 countdown. Safe to call from Play or Restart.</summary>
        public void StartGame()
        {
            StopAllCoroutines();
            Time.timeScale = 1f;
            State = GameState.Countdown;

            if (hitParticles != null)
            {
                hitParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            if (pipeSpawner != null)
            {
                pipeSpawner.ClearPipes();
            }

            if (scoreManager != null)
            {
                scoreManager.ResetScore();
            }

            if (bird != null)
            {
                bird.ResetBird();
            }

            if (uiManager != null)
            {
                uiManager.HidePause();
                uiManager.HideGameOver();
                uiManager.HideMainMenu();
                uiManager.HideHud(0f); // the score HUD stays hidden during the countdown
                uiManager.ShowCountdown();
            }

            StartCoroutine(CountdownRoutine());
        }

        private IEnumerator CountdownRoutine()
        {
            State = GameState.Countdown;

            // "3", "2", "1" - each one pops in, plays a tick and stays for countdownStep seconds.
            string[] steps = { "3", "2", "1" };
            for (int i = 0; i < steps.Length; i++)
            {
                if (uiManager != null)
                {
                    uiManager.SetCountdownText(steps[i], false);
                }

                if (audioManager != null)
                {
                    audioManager.PlayCountdown();
                }

                yield return new WaitForSecondsRealtime(countdownStep);
            }

            // "GO!" - the round officially starts at this exact moment.
            if (uiManager != null)
            {
                uiManager.SetCountdownText("GO!", true);
            }

            if (audioManager != null)
            {
                audioManager.PlayGo();
            }

            State = GameState.Playing;

            // The score HUD fades in together with the "GO!" pop.
            if (uiManager != null)
            {
                uiManager.ShowHud();
            }

            if (bird != null)
            {
                bird.BeginFlight();
                bird.EnableControl();
            }

            if (pipeSpawner != null)
            {
                pipeSpawner.StartSpawning();
            }

            yield return new WaitForSecondsRealtime(0.6f);

            if (uiManager != null)
            {
                uiManager.HideCountdown();
            }
        }

        // ------------------------------------------------------------------
        // UI request handlers
        // ------------------------------------------------------------------

        private void HandlePlayRequested()
        {
            if (State != GameState.MainMenu)
            {
                return;
            }

            StartGame();
        }

        private void HandleRestartRequested()
        {
            if (State != GameState.GameOver && State != GameState.Paused)
            {
                return;
            }

            Time.timeScale = 1f;
            StartGame();
        }

        private void HandleMainMenuRequested()
        {
            if (State == GameState.MainMenu)
            {
                return;
            }

            EnterMainMenu();
        }

        private void HandlePauseRequested()
        {
            if (State == GameState.Playing)
            {
                PauseGame();
            }
        }

        private void HandleResumeRequested()
        {
            if (State == GameState.Paused)
            {
                ResumeGame();
            }
        }

        private void HandleSoundToggleRequested()
        {
            if (audioManager != null)
            {
                audioManager.ToggleSound();
            }
        }

        private void HandleMusicToggleRequested()
        {
            if (audioManager != null)
            {
                audioManager.ToggleMusic();
            }
        }

        private void HandleAudioSettingsChanged(bool soundOn, bool musicOn)
        {
            if (uiManager != null)
            {
                uiManager.RefreshAudio(soundOn, musicOn);
            }
        }

        // ------------------------------------------------------------------
        // Pause
        // ------------------------------------------------------------------

        /// <summary>Pauses gameplay or resumes it if already paused.</summary>
        public void TogglePause()
        {
            if (State == GameState.Playing)
            {
                PauseGame();
            }
            else if (State == GameState.Paused)
            {
                ResumeGame();
            }
        }

        /// <summary>Freezes time (timeScale = 0) and shows the pause panel.</summary>
        public void PauseGame()
        {
            if (State != GameState.Playing)
            {
                return;
            }

            State = GameState.Paused;
            Time.timeScale = 0f;

            // Stop the bird from reacting to flapping input while the pause panel is open.
            if (bird != null)
            {
                bird.DisableControl();
            }

            if (uiManager != null)
            {
                uiManager.ShowPause();
            }
        }

        /// <summary>Unfreezes time and hides the pause panel.</summary>
        public void ResumeGame()
        {
            if (State != GameState.Paused)
            {
                return;
            }

            Time.timeScale = 1f;
            State = GameState.Playing;

            if (bird != null && !bird.IsDead)
            {
                bird.EnableControl();
            }

            if (uiManager != null)
            {
                uiManager.HidePause();
            }
        }

        // ------------------------------------------------------------------
        // Gameplay event handlers
        // ------------------------------------------------------------------

        private void HandleBirdFlapped()
        {
            if (State != GameState.Playing)
            {
                return;
            }

            if (audioManager != null)
            {
                audioManager.PlayFlap();
            }
        }

        private void HandlePipePassed(Pipe pipe)
        {
            // Ignore triggers that arrive after the round has ended.
            if (State != GameState.Playing)
            {
                return;
            }

            if (scoreManager != null)
            {
                scoreManager.AddPoint();
            }

            if (uiManager != null)
            {
                uiManager.SetScore(scoreManager != null ? scoreManager.Score : 0);
                uiManager.PunchScore();
            }

            if (audioManager != null)
            {
                audioManager.PlayPoint();
            }
        }

        private void HandleBirdHit(Vector2 hitPoint)
        {
            // A crash only counts while a round is actually being played.
            if (State != GameState.Playing)
            {
                return;
            }

            State = GameState.GameOver;

            if (bird != null)
            {
                bird.DisableControl();
            }

            // Freeze the pipes in place.
            if (pipeSpawner != null)
            {
                pipeSpawner.StopSpawning();
            }

            // Juice: camera shake + particle burst at the collision point.
            if (cameraShake != null)
            {
                cameraShake.Shake();
            }

            if (hitParticles != null)
            {
                hitParticles.transform.position = new Vector3(hitPoint.x, hitPoint.y, 0f);
                hitParticles.Play();
            }

            if (audioManager != null)
            {
                audioManager.PlayHit();
                audioManager.PlayGameOver();
            }

            StartCoroutine(DeathRoutine());
        }

        /// <summary>
        /// Lets the dead bird tumble to the ground for a moment in real time, then freezes the
        /// game and shows the Game Over panel with the final / best score.
        /// </summary>
        private IEnumerator DeathRoutine()
        {
            yield return new WaitForSecondsRealtime(deathDelay);

            Time.timeScale = 0f;

            // Save the high score first so the "best" we display already includes this round.
            bool isNewBest = scoreManager != null && scoreManager.CommitHighScore();
            int score = scoreManager != null ? scoreManager.Score : 0;
            int best = scoreManager != null ? scoreManager.HighScore : 0;

            if (uiManager != null)
            {
                uiManager.ShowGameOver(score, best, isNewBest);
            }
        }

        // ------------------------------------------------------------------
        // Quit
        // ------------------------------------------------------------------

        /// <summary>Closes the application (and stops Play mode when inside the Unity Editor).</summary>
        public void QuitGame()
        {
            PlayerPrefs.Save();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
