using System;
using UnityEngine;

namespace FloppyBird
{
    /// <summary>
    /// Keeps track of the current score and the all-time best score (saved with PlayerPrefs).
    ///
    /// The high score is only written to disk in <see cref="CommitHighScore"/>, which the
    /// GameManager calls when a round ends - that avoids saving on every single point.
    /// </summary>
    public class ScoreManager : MonoBehaviour
    {
        [Tooltip("PlayerPrefs key used to remember the best score between sessions.")]
        [SerializeField] private string highScoreKey = "HighScore";

        private int _score;
        private int _highScore;

        /// <summary>Points earned in the current round.</summary>
        public int Score => _score;

        /// <summary>Best score ever recorded on this device.</summary>
        public int HighScore => _highScore;

        /// <summary>Raised whenever the current score changes.</summary>
        public event Action<int> ScoreChanged;

        private void Awake()
        {
            _highScore = PlayerPrefs.GetInt(highScoreKey, 0);
        }

        /// <summary>Sets the round score back to zero (without touching the high score).</summary>
        public void ResetScore()
        {
            _score = 0;
            ScoreChanged?.Invoke(_score);
        }

        /// <summary>Adds one point and notifies listeners.</summary>
        public void AddPoint(int amount = 1)
        {
            _score += amount;
            ScoreChanged?.Invoke(_score);
        }

        /// <summary>
        /// Compares the finished round's score with the saved high score. If it is a new best,
        /// saves it immediately and returns <c>true</c>; otherwise returns <c>false</c>.
        /// </summary>
        public bool CommitHighScore()
        {
            if (_score <= _highScore)
            {
                return false;
            }

            _highScore = _score;
            PlayerPrefs.SetInt(highScoreKey, _highScore);
            PlayerPrefs.Save();
            return true;
        }

        /// <summary>Forgets the saved high score. Useful for tests or a "Reset progress" button.</summary>
        public void ResetHighScore()
        {
            _highScore = 0;
            PlayerPrefs.DeleteKey(highScoreKey);
            PlayerPrefs.Save();
        }
    }
}
