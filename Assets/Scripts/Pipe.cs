using System;
using UnityEngine;

namespace FloppyBird
{
    /// <summary>
    /// One pair of pipes (top + bottom). The <see cref="PipeSpawner"/> instantiates this prefab,
    /// calls <see cref="Initialize"/> with a random gap position, and the pipe slides left on its own
    /// until it leaves the screen and destroys itself.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Pipe : MonoBehaviour
    {
        [Header("Movement")]
        [Tooltip("Leftward speed in world units per second. Set by the spawner when the pipe is created.")]
        [SerializeField] private float speed = 2.6f;

        [Tooltip("World X below which the pipe is destroyed. Set by the spawner.")]
        [SerializeField] private float destroyX = -6f;

        [Header("Layout (local Y coordinates)")]
        [Tooltip("How far above the pipe's origin the top pipe body must reach. Keep above the camera's top edge.")]
        [SerializeField] private float topExitY = 6.6f;

        [Tooltip("How far below the pipe's origin the bottom pipe body must reach. Keep below the camera's bottom edge.")]
        [SerializeField] private float bottomExitY = -6.6f;

        [Tooltip("The body pieces tuck this far under the caps so there is never a visual or collision gap.")]
        [SerializeField] private float capOverlap = 0.04f;

        [Tooltip("Colliders are slightly narrower than the sprites to keep the game feeling fair.")]
        [SerializeField] private float colliderWidthPadding = 0.06f;

        [Header("References")]
        [SerializeField] private SpriteRenderer topCap;
        [SerializeField] private SpriteRenderer topBody;
        [SerializeField] private SpriteRenderer bottomCap;
        [SerializeField] private SpriteRenderer bottomBody;
        [SerializeField] private BoxCollider2D topCapCollider;
        [SerializeField] private BoxCollider2D topBodyCollider;
        [SerializeField] private BoxCollider2D bottomCapCollider;
        [SerializeField] private BoxCollider2D bottomBodyCollider;
        [SerializeField] private ScoreTrigger scoreTrigger;

        private bool _moving = true;
        private bool _hasPassed;

        /// <summary>Raised once, the moment the bird has fully passed this pipe.</summary>
        public event Action<Pipe> Passed;

        /// <summary>Current leftward speed in units per second.</summary>
        public float Speed => speed;

        /// <summary>World Y of the centre of the gap for this pipe.</summary>
        public float GapCenterY { get; private set; }

        /// <summary>Height of the opening between the top and bottom pipe.</summary>
        public float GapSize { get; private set; }

        private void Awake()
        {
            if (scoreTrigger != null)
            {
                scoreTrigger.SetPipe(this);
            }
        }

        /// <summary>
        /// Positions the top and bottom pipe halves around <paramref name="gapCenterY"/> and starts moving.
        /// Called once right after the pipe is instantiated.
        /// </summary>
        public void Initialize(float gapCenterY, float gapSize, float moveSpeed, float destroyPositionX)
        {
            speed = moveSpeed;
            destroyX = destroyPositionX;
            GapCenterY = gapCenterY;
            GapSize = gapSize;
            _hasPassed = false;
            _moving = true;

            float capHeight = topCap.sprite.bounds.size.y;
            float capWidth = topCap.sprite.bounds.size.x;
            float bodyWidth = topBody.sprite.bounds.size.x;

            float gapBottom = gapCenterY - gapSize * 0.5f;
            float gapTop = gapCenterY + gapSize * 0.5f;

            // ---- Bottom half: cap hangs just below the gap, body runs down off-screen ----
            bottomCap.transform.localPosition = new Vector3(0f, gapBottom - capHeight * 0.5f, 0f);
            SetPartSize(bottomCap, bottomCapCollider, capWidth, capHeight);

            float bottomBodyTop = gapBottom - capHeight + capOverlap;
            float bottomBodyLength = Mathf.Max(0.1f, bottomBodyTop - bottomExitY);
            SetPartSize(bottomBody, bottomBodyCollider, bodyWidth, bottomBodyLength);
            bottomBody.transform.localPosition = new Vector3(0f, bottomBodyTop - bottomBodyLength * 0.5f, 0f);

            // ---- Top half: cap hangs just above the gap, body runs up off-screen ----
            topCap.transform.localPosition = new Vector3(0f, gapTop + capHeight * 0.5f, 0f);
            SetPartSize(topCap, topCapCollider, capWidth, capHeight);

            float topBodyBottom = gapTop + capHeight - capOverlap;
            float topBodyLength = Mathf.Max(0.1f, topExitY - topBodyBottom);
            SetPartSize(topBody, topBodyCollider, bodyWidth, topBodyLength);
            topBody.transform.localPosition = new Vector3(0f, topBodyBottom + topBodyLength * 0.5f, 0f);

            // ---- Score trigger: thin vertical slice across the gap centre ----
            if (scoreTrigger != null)
            {
                scoreTrigger.transform.localPosition = new Vector3(0f, gapCenterY, 0f);

                // The trigger only needs to cover the gap (not the pipes), so size it to gapSize.
                if (scoreTrigger.TryGetComponent(out BoxCollider2D triggerCollider))
                {
                    triggerCollider.size = new Vector2(0.2f, gapSize);
                    triggerCollider.isTrigger = true;
                }
            }
        }

        /// <summary>Enables or disables sliding. The spawner freezes all pipes when the bird dies.</summary>
        public void SetMoving(bool moving)
        {
            _moving = moving;
        }

        /// <summary>Called by the ScoreTrigger when the bird enters the gap. Only counts once per pipe.</summary>
        public void NotifyPassed()
        {
            if (_hasPassed)
            {
                return;
            }

            _hasPassed = true;
            Passed?.Invoke(this);
        }

        private void FixedUpdate()
        {
            if (!_moving)
            {
                return;
            }

            Vector3 position = transform.position;
            position.x -= speed * Time.fixedDeltaTime;
            transform.position = position;

            if (position.x < destroyX)
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Sizes a tiled renderer and its matching box collider. Using the tiled draw mode means
        /// one tiny seamless texture can fill any pipe length without stretching.
        /// </summary>
        private void SetPartSize(SpriteRenderer renderer, BoxCollider2D collider, float width, float height)
        {
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.tileMode = SpriteTileMode.Continuous;
            renderer.size = new Vector2(width, height);

            collider.size = new Vector2(width - colliderWidthPadding, height);
            collider.offset = Vector2.zero;
        }

        private void OnDrawGizmosSelected()
        {
            // Visualise how far the pipe bodies reach (handy when tweaking topExitY / bottomExitY).
            Gizmos.color = new Color(1f, 0.6f, 0f, 0.6f);
            Gizmos.DrawLine(new Vector3(0f, topExitY, 0f), new Vector3(0f, bottomExitY, 0f));
        }
    }
}
