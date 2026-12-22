using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FloppyBird
{
    /// <summary>
    /// Owns every piece of on-screen UI: the main menu, the in-game HUD, the 3-2-1 countdown,
    /// the pause panel and the Game Over panel.
    ///
    /// UIManager never changes the game itself. Button clicks are re-published as C# events
    /// (<see cref="PlayRequested"/>, <see cref="RestartRequested"/>, ...) and the GameManager
    /// listens to them. All animations use UNSCALED time so menus still fade while
    /// Time.timeScale is 0 (paused).
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        // ------------------------------------------------------------------
        // Inspector references (assigned by the editor builder / in the Canvas)
        // ------------------------------------------------------------------
        [Header("Main Menu")]
        [SerializeField] private CanvasGroup mainMenuGroup;
        [SerializeField] private TMP_Text menuHighScoreText;
        [SerializeField] private Button playButton;
        [SerializeField] private Button quitButton;

        [Header("HUD")]
        [SerializeField] private CanvasGroup hudGroup;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private Button pauseButton;

        [Header("Countdown")]
        [SerializeField] private CanvasGroup countdownGroup;
        [SerializeField] private TMP_Text countdownText;
        [SerializeField] private Color countdownColor = Color.white;
        [SerializeField] private Color goColor = new Color(1f, 0.86f, 0.2f, 1f);

        [Header("Pause")]
        [SerializeField] private CanvasGroup pauseGroup;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button pauseRestartButton;
        [SerializeField] private Button pauseMenuButton;

        [Header("Game Over")]
        [SerializeField] private CanvasGroup gameOverGroup;
        [SerializeField] private RectTransform gameOverCard;
        [SerializeField] private TMP_Text gameOverScoreText;
        [SerializeField] private TMP_Text gameOverBestText;
        [SerializeField] private GameObject newBestBadge;
        [SerializeField] private Button gameOverRestartButton;
        [SerializeField] private Button gameOverMenuButton;

        [Header("Audio Toggles")]
        [SerializeField] private Button[] soundButtons;
        [SerializeField] private Button[] musicButtons;
        [SerializeField] private Image[] soundIcons;
        [SerializeField] private Image[] musicIcons;
        [SerializeField] private Sprite soundOnSprite;
        [SerializeField] private Sprite soundOffSprite;
        [SerializeField] private Sprite musicOnSprite;
        [SerializeField] private Sprite musicOffSprite;

        [Header("Animation")]
        [SerializeField] private float panelFadeDuration = 0.3f;

        // ------------------------------------------------------------------
        // Events: the UI announces what the player wants, the GameManager decides what happens.
        // ------------------------------------------------------------------
        public event Action PlayRequested;
        public event Action RestartRequested;
        public event Action MainMenuRequested;
        public event Action QuitRequested;
        public event Action PauseRequested;
        public event Action ResumeRequested;
        public event Action SoundToggleRequested;
        public event Action MusicToggleRequested;

        // Per-panel fade coroutine handles so a new fade can cancel the old one.
        private Coroutine _mainRoutine;
        private Coroutine _hudRoutine;
        private Coroutine _pauseRoutine;
        private Coroutine _gameOverRoutine;
        private Coroutine _countdownRoutine;

        // Animation helpers.
        private Coroutine _scorePunchRoutine;
        private Coroutine _countdownPopRoutine;
        private Coroutine _badgePopRoutine;
        private Vector3 _scoreBaseScale = Vector3.one;
        private Vector3 _countdownBaseScale = Vector3.one;
        private Vector3 _gameOverCardBaseScale = Vector3.one;
        private Vector3 _badgeBaseScale = Vector3.one;

        private void Awake()
        {
            // Cache the "resting" scales of the animated elements (we animate relative to these).
            if (scoreText != null)
            {
                _scoreBaseScale = scoreText.rectTransform.localScale;
            }

            if (countdownText != null)
            {
                _countdownBaseScale = countdownText.rectTransform.localScale;
            }

            if (gameOverCard != null)
            {
                _gameOverCardBaseScale = gameOverCard.localScale;
            }

            if (newBestBadge != null)
            {
                _badgeBaseScale = newBestBadge.transform.localScale;
            }

            WireButtons();

            // Sensible starting state. GameManager.Start() will call ShowMainMenu afterwards.
            ApplyImmediate(mainMenuGroup, 1f, true);
            ApplyImmediate(hudGroup, 0f, false);
            ApplyImmediate(pauseGroup, 0f, false);
            ApplyImmediate(gameOverGroup, 0f, false);
            ApplyImmediate(countdownGroup, 0f, false);
        }

        /// <summary>Connects every Button's onClick to the matching request event.</summary>
        private void WireButtons()
        {
            if (playButton != null) playButton.onClick.AddListener(() => { ClearSelection(); PlayRequested?.Invoke(); });
            if (quitButton != null) quitButton.onClick.AddListener(() => { ClearSelection(); QuitRequested?.Invoke(); });
            if (pauseButton != null) pauseButton.onClick.AddListener(() => { ClearSelection(); PauseRequested?.Invoke(); });
            if (resumeButton != null) resumeButton.onClick.AddListener(() => { ClearSelection(); ResumeRequested?.Invoke(); });
            if (pauseRestartButton != null) pauseRestartButton.onClick.AddListener(() => { ClearSelection(); RestartRequested?.Invoke(); });
            if (pauseMenuButton != null) pauseMenuButton.onClick.AddListener(() => { ClearSelection(); MainMenuRequested?.Invoke(); });
            if (gameOverRestartButton != null) gameOverRestartButton.onClick.AddListener(() => { ClearSelection(); RestartRequested?.Invoke(); });
            if (gameOverMenuButton != null) gameOverMenuButton.onClick.AddListener(() => { ClearSelection(); MainMenuRequested?.Invoke(); });

            if (soundButtons != null)
            {
                foreach (Button button in soundButtons)
                {
                    if (button != null) button.onClick.AddListener(() => { ClearSelection(); SoundToggleRequested?.Invoke(); });
                }
            }

            if (musicButtons != null)
            {
                foreach (Button button in musicButtons)
                {
                    if (button != null) button.onClick.AddListener(() => { ClearSelection(); MusicToggleRequested?.Invoke(); });
                }
            }
        }

        // ------------------------------------------------------------------
        // Main menu
        // ------------------------------------------------------------------

        /// <summary>Shows the main menu with the saved high score. Pass true to skip the fade-in.</summary>
        public void ShowMainMenu(int highScore, bool instant = false)
        {
            if (menuHighScoreText != null)
            {
                menuHighScoreText.text = "BEST  " + highScore;
            }

            if (newBestBadge != null)
            {
                newBestBadge.SetActive(false);
            }

            _mainRoutine = FadePanel(mainMenuGroup, _mainRoutine, 1f, instant ? 0f : 0.45f, true);
            _hudRoutine = FadePanel(hudGroup, _hudRoutine, 0f, 0f, false);
            _pauseRoutine = FadePanel(pauseGroup, _pauseRoutine, 0f, 0f, false);
            _gameOverRoutine = FadePanel(gameOverGroup, _gameOverRoutine, 0f, 0f, false);
            _countdownRoutine = FadePanel(countdownGroup, _countdownRoutine, 0f, 0f, false);
        }

        /// <summary>Fades the main menu out (called right before a round starts).</summary>
        public void HideMainMenu(float duration = 0.22f)
        {
            _mainRoutine = FadePanel(mainMenuGroup, _mainRoutine, 0f, duration, false);
        }

        // ------------------------------------------------------------------
        // HUD
        // ------------------------------------------------------------------

        /// <summary>Shows the score HUD and resets the displayed score to zero.</summary>
        public void ShowHud()
        {
            SetScore(0);
            _hudRoutine = FadePanel(hudGroup, _hudRoutine, 1f, 0.25f, true);
        }

        /// <summary>Hides the score HUD. Pass 0 to hide it instantly (no fade).</summary>
        public void HideHud(float duration = 0.15f)
        {
            _hudRoutine = FadePanel(hudGroup, _hudRoutine, 0f, duration, false);
        }

        /// <summary>Updates the big score number at the top of the screen.</summary>
        public void SetScore(int score)
        {
            if (scoreText != null)
            {
                scoreText.text = score.ToString();
            }
        }

        /// <summary>Plays a quick "pop" on the score number whenever a pipe is passed.</summary>
        public void PunchScore()
        {
            if (scoreText == null)
            {
                return;
            }

            if (_scorePunchRoutine != null)
            {
                StopCoroutine(_scorePunchRoutine);
            }

            _scorePunchRoutine = StartCoroutine(PunchRoutine(scoreText.rectTransform, _scoreBaseScale, 1.38f, 0.3f));
        }

        // ------------------------------------------------------------------
        // Countdown
        // ------------------------------------------------------------------

        /// <summary>Makes the countdown label visible.</summary>
        public void ShowCountdown()
        {
            _countdownRoutine = FadePanel(countdownGroup, _countdownRoutine, 1f, 0f, false);
        }

        /// <summary>Shows a countdown label ("3", "2", "1" or "GO!") with a bouncy pop animation.</summary>
        public void SetCountdownText(string text, bool isGo = false)
        {
            if (countdownText == null)
            {
                return;
            }

            countdownText.text = text;
            countdownText.color = isGo ? goColor : countdownColor;

            if (countdownGroup != null)
            {
                countdownGroup.alpha = 1f;
            }

            if (_countdownPopRoutine != null)
            {
                StopCoroutine(_countdownPopRoutine);
            }

            _countdownPopRoutine = StartCoroutine(CountdownPopRoutine());
        }

        /// <summary>Fades the countdown label away after "GO!".</summary>
        public void HideCountdown()
        {
            _countdownRoutine = FadePanel(countdownGroup, _countdownRoutine, 0f, 0.25f, false);
        }

        private IEnumerator CountdownPopRoutine()
        {
            RectTransform rect = countdownText.rectTransform;
            float elapsed = 0f;

            // Phase 1: burst in from small to slightly bigger than normal (0.14 s).
            const float growTime = 0.14f;
            while (elapsed < growTime)
            {
                elapsed += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(elapsed / growTime);
                k = 1f - (1f - k) * (1f - k); // ease-out
                rect.localScale = _countdownBaseScale * Mathf.Lerp(0.35f, 1.18f, k);
                yield return null;
            }

            // Phase 2: settle back to normal size (0.09 s).
            elapsed = 0f;
            const float settleTime = 0.09f;
            while (elapsed < settleTime)
            {
                elapsed += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(elapsed / settleTime);
                rect.localScale = _countdownBaseScale * Mathf.Lerp(1.18f, 1f, k);
                yield return null;
            }

            rect.localScale = _countdownBaseScale;
            _countdownPopRoutine = null;
        }

        // ------------------------------------------------------------------
        // Pause
        // ------------------------------------------------------------------

        /// <summary>Fades the pause panel in.</summary>
        public void ShowPause()
        {
            _pauseRoutine = FadePanel(pauseGroup, _pauseRoutine, 1f, 0.2f, true);
        }

        /// <summary>Fades the pause panel out.</summary>
        public void HidePause()
        {
            _pauseRoutine = FadePanel(pauseGroup, _pauseRoutine, 0f, 0.15f, false);
        }

        // ------------------------------------------------------------------
        // Game Over
        // ------------------------------------------------------------------

        /// <summary>
        /// Shows the Game Over panel with the final score and best score.
        /// When <paramref name="isNewBest"/> is true the "NEW BEST!" badge pops in.
        /// </summary>
        public void ShowGameOver(int score, int bestScore, bool isNewBest)
        {
            if (gameOverScoreText != null)
            {
                gameOverScoreText.text = score.ToString();
            }

            if (gameOverBestText != null)
            {
                gameOverBestText.text = bestScore.ToString();
            }

            if (newBestBadge != null)
            {
                newBestBadge.SetActive(isNewBest);
            }

            _gameOverRoutine = FadePanel(gameOverGroup, _gameOverRoutine, 1f, panelFadeDuration + 0.05f, true);

            if (_scorePunchRoutine != null)
            {
                StopCoroutine(_scorePunchRoutine);
                _scorePunchRoutine = null;
            }

            if (gameOverCard != null)
            {
                StartCoroutine(CardPopRoutine());
            }

            if (isNewBest && newBestBadge != null)
            {
                if (_badgePopRoutine != null)
                {
                    StopCoroutine(_badgePopRoutine);
                }

                _badgePopRoutine = StartCoroutine(BadgePopRoutine());
            }
        }

        /// <summary>Fades the Game Over panel out.</summary>
        public void HideGameOver()
        {
            _gameOverRoutine = FadePanel(gameOverGroup, _gameOverRoutine, 0f, 0.15f, false);

            if (newBestBadge != null)
            {
                newBestBadge.SetActive(false);
            }
        }

        private IEnumerator CardPopRoutine()
        {
            // The card scales up from 0.86 to 1.0 with a gentle overshoot while the panel fades in.
            float elapsed = 0f;
            const float duration = 0.4f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(elapsed / duration);

                // Ease-out-back curve: slightly overshoots 1 then settles.
                const float c1 = 1.70158f;
                const float c3 = c1 + 1f;
                float eased = 1f + c3 * Mathf.Pow(k - 1f, 3f) + c1 * Mathf.Pow(k - 1f, 2f);

                gameOverCard.localScale = _gameOverCardBaseScale * Mathf.LerpUnclamped(0.86f, 1f, eased);
                yield return null;
            }

            gameOverCard.localScale = _gameOverCardBaseScale;
        }

        private IEnumerator BadgePopRoutine()
        {
            if (newBestBadge == null)
            {
                yield break;
            }

            Transform badge = newBestBadge.transform;
            float elapsed = 0f;
            const float duration = 0.45f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(elapsed / duration);
                const float c1 = 1.70158f;
                const float c3 = c1 + 1f;
                float eased = 1f + c3 * Mathf.Pow(k - 1f, 3f) + c1 * Mathf.Pow(k - 1f, 2f);
                badge.localScale = _badgeBaseScale * Mathf.LerpUnclamped(0.2f, 1f, eased);
                yield return null;
            }

            badge.localScale = _badgeBaseScale;
        }

        // ------------------------------------------------------------------
        // Audio toggle icons
        // ------------------------------------------------------------------

        /// <summary>Swaps the speaker / music icons to match the current audio settings.</summary>
        public void RefreshAudio(bool soundOn, bool musicOn)
        {
            if (soundIcons != null)
            {
                foreach (Image icon in soundIcons)
                {
                    if (icon != null) icon.sprite = soundOn ? soundOnSprite : soundOffSprite;
                }
            }

            if (musicIcons != null)
            {
                foreach (Image icon in musicIcons)
                {
                    if (icon != null) icon.sprite = musicOn ? musicOnSprite : musicOffSprite;
                }
            }
        }

        // ------------------------------------------------------------------
        // Shared animation helpers
        // ------------------------------------------------------------------

        private static void ApplyImmediate(CanvasGroup group, float alpha, bool interactive)
        {
            if (group == null)
            {
                return;
            }

            group.alpha = alpha;
            group.interactable = interactive;
            group.blocksRaycasts = interactive;
        }

        /// <summary>
        /// Starts (or restarts) a fade on a panel and returns the new coroutine handle.
        /// The caller stores the handle in the matching field. The old fade coroutine is
        /// cancelled first so quick clicks never fight over the same CanvasGroup.
        /// </summary>
        private Coroutine FadePanel(CanvasGroup group, Coroutine running, float targetAlpha, float duration, bool interactiveAtEnd)
        {
            if (group == null)
            {
                return null;
            }

            if (running != null)
            {
                StopCoroutine(running);
            }

            if (duration <= 0f)
            {
                ApplyImmediate(group, targetAlpha, interactiveAtEnd && targetAlpha > 0.5f);
                return null;
            }

            return StartCoroutine(FadeRoutine(group, targetAlpha, duration, interactiveAtEnd));
        }

        private IEnumerator FadeRoutine(CanvasGroup group, float targetAlpha, float duration, bool interactiveAtEnd)
        {
            float startAlpha = group.alpha;
            float elapsed = 0f;

            // While fading, the panel should not accept clicks.
            group.interactable = false;
            group.blocksRaycasts = false;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(elapsed / duration);
                k = k * k * (3f - 2f * k); // smoothstep easing
                group.alpha = Mathf.LerpUnclamped(startAlpha, targetAlpha, k);
                yield return null;
            }

            group.alpha = targetAlpha;
            bool visible = targetAlpha > 0.5f;
            group.interactable = interactiveAtEnd && visible;
            group.blocksRaycasts = interactiveAtEnd && visible;
        }

        private static IEnumerator PunchRoutine(RectTransform rect, Vector3 baseScale, float punchScale, float duration)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(elapsed / duration);

                // Quick swell then ease back to normal: sin curve looks like a happy bounce.
                float swell = Mathf.Sin(k * Mathf.PI);
                rect.localScale = baseScale * (1f + (punchScale - 1f) * swell);
                yield return null;
            }

            rect.localScale = baseScale;
        }

        /// <summary>
        /// Removes the "selected" state from a clicked button. Without this a focused button
        /// could be re-triggered by the Space/Enter submit keys later on.
        /// </summary>
        private static void ClearSelection()
        {
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }
    }
}
