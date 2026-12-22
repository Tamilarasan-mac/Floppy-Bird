using UnityEngine;

namespace FloppyBird
{
    /// <summary>
    /// Makes the camera jiggle for a fraction of a second. Used as juicy feedback when the bird crashes.
    /// Runs on unscaled time so it still works if the game is ever paused/frozen.
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        [Tooltip("How far (in world units) the camera can move from its rest position.")]
        [SerializeField] private float magnitude = 0.26f;

        [Tooltip("How long the shake lasts, in seconds of real time.")]
        [SerializeField] private float duration = 0.3f;

        private Vector3 _restPosition;
        private Coroutine _shakeRoutine;
        private bool _hasRestPosition;

        private void Awake()
        {
            CacheRestPosition();
        }

        private void CacheRestPosition()
        {
            if (!_hasRestPosition)
            {
                _restPosition = transform.localPosition;
                _hasRestPosition = true;
            }
        }

        /// <summary>Starts a shake. Calling it again while shaking simply restarts the effect.</summary>
        public void Shake()
        {
            Shake(magnitude, duration);
        }

        /// <summary>Starts a shake with a custom strength and length (useful for bigger crashes).</summary>
        public void Shake(float strength, float length)
        {
            CacheRestPosition();

            if (_shakeRoutine != null)
            {
                StopCoroutine(_shakeRoutine);
            }

            _shakeRoutine = StartCoroutine(ShakeRoutine(strength, length));
        }

        private System.Collections.IEnumerator ShakeRoutine(float strength, float length)
        {
            float elapsed = 0f;

            while (elapsed < length)
            {
                elapsed += Time.unscaledDeltaTime;

                // Fade the shake out linearly so it settles smoothly.
                float fade = 1f - Mathf.Clamp01(elapsed / length);
                Vector2 offset = Random.insideUnitCircle * (strength * fade);
                transform.localPosition = _restPosition + new Vector3(offset.x, offset.y, 0f);

                yield return null;
            }

            transform.localPosition = _restPosition;
            _shakeRoutine = null;
        }

        private void OnDisable()
        {
            // Never leave the camera offset if this component gets disabled mid-shake.
            if (_hasRestPosition)
            {
                transform.localPosition = _restPosition;
            }
        }
    }
}
