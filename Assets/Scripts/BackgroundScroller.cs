using UnityEngine;

namespace FloppyBird
{
    /// <summary>
    /// Moves a background layer to the left and wraps it around seamlessly.
    ///
    /// Each layer (clouds, city, ground) has TWO copies of its sprite side by side, each
    /// <see cref="layerWidth"/> units wide. When the layer has scrolled a full width to the left,
    /// we snap it back to the right by exactly one width - because the two copies are identical,
    /// the jump is invisible and the scrolling looks infinite.
    /// </summary>
    public class BackgroundScroller : MonoBehaviour
    {
        [Tooltip("Width of ONE copy of the layer in world units. The second copy sits at local X = +layerWidth.")]
        [SerializeField] private float layerWidth = 15.36f;

        [Tooltip("Scroll speed in world units per second. Parallax: clouds slow, ground fast.")]
        [SerializeField] private float speed = 1f;

        private Vector3 _startPosition;
        private bool _hasStartPosition;

        private void Awake()
        {
            _startPosition = transform.localPosition;
            _hasStartPosition = true;
        }

        private void Update()
        {
            if (!_hasStartPosition || Mathf.Approximately(speed, 0f))
            {
                return;
            }

            // Time.deltaTime is automatically 0 while the game is paused (Time.timeScale = 0).
            Vector3 position = transform.localPosition;
            position.x -= speed * Time.deltaTime;

            // Once the first copy has fully left the screen, jump back by exactly one layer width.
            if (position.x <= _startPosition.x - layerWidth)
            {
                position.x += layerWidth;
            }

            transform.localPosition = position;
        }

        /// <summary>Lets other scripts (for example a game speed ramp) change the scroll speed at runtime.</summary>
        public void SetSpeed(float newSpeed)
        {
            speed = newSpeed;
        }
    }
}
