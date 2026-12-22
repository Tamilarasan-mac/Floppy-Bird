using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace FloppyBird
{
    /// <summary>
    /// Controls everything about the player's bird: player input (flap), manual rotation,
    /// wing animation, idle hovering on the menu and collision reporting.
    ///
    /// The Bird deliberately does NOT know about the GameManager. It simply raises events
    /// (<see cref="Flapped"/>, <see cref="Hit"/>) and lets the GameManager decide what they mean.
    /// That keeps this script reusable and easy to test.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(Animator))]
    public class Bird : MonoBehaviour
    {
        [Header("Flight")]
        [Tooltip("Upward speed applied every time the player taps.")]
        [SerializeField] private float flapVelocity = 6.2f;

        [Tooltip("Gravity multiplier used while flying. Physics2D gravity is -9.81, so 3 = -29.43 u/s².")]
        [SerializeField] private float gravityScale = 3f;

        [Tooltip("Terminal velocity so the bird never falls absurdly fast.")]
        [SerializeField] private float maxFallSpeed = -9.5f;

        [Tooltip("Small upward bounce after bumping into a pipe (classic Flappy Bird feel).")]
        [SerializeField] private float deathBounceVelocity = 2.0f;

        [Header("Rotation")]
        [Tooltip("Tilt (degrees) while moving upward.")]
        [SerializeField] private float upwardAngle = 28f;

        [Tooltip("Maximum nose-dive angle (degrees / negative) while falling.")]
        [SerializeField] private float downwardAngle = -78f;

        [Tooltip("How many degrees the bird tilts per unit of falling speed.")]
        [SerializeField] private float fallTiltMultiplier = 8.5f;

        [Tooltip("How quickly the bird snaps nose-up after a flap.")]
        [SerializeField] private float rotationSpeedUp = 16f;

        [Tooltip("How quickly the bird noses down while falling.")]
        [SerializeField] private float rotationSpeedDown = 5.5f;

        [Header("Idle Hover (menu / countdown)")]
        [Tooltip("World position the bird hovers around before a round starts.")]
        [SerializeField] private Vector2 startPosition = new Vector2(-1.2f, 0.5f);

        [SerializeField] private float idleBobSpeed = 3.6f;
        [SerializeField] private float idleBobHeight = 0.14f;
        [SerializeField] private float idleTiltDegrees = 7f;

        // Cached components (looked up once in Awake instead of every frame).
        private Rigidbody2D _rb;
        private Animator _animator;

        // Animator parameter + state hashes (faster and typo-proof compared to strings).
        private static readonly int FlapTrigger = Animator.StringToHash("Flap");
        private static readonly int GlideState = Animator.StringToHash("Glide");

        // Small state machine flags.
        private bool _isIdling;        // hovering on the menu / during the countdown
        private bool _controlEnabled;  // true only while the round is actually being played
        private bool _isDead;          // after a collision

        private Vector2 _idleCenter;
        private float _idleTime;

        /// <summary>Raised every time the bird flaps (the GameManager uses it to play the flap sound).</summary>
        public event Action Flapped;

        /// <summary>Raised once when the bird hits a pipe or the ground, with the world-space hit point.</summary>
        public event Action<Vector2> Hit;

        /// <summary>True while the player is allowed to flap.</summary>
        public bool ControlEnabled => _controlEnabled;

        /// <summary>True after a collision has ended the round for this bird.</summary>
        public bool IsDead => _isDead;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();

            // These two values are driven by this script, so enforce them at runtime.
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
        }

        private void Update()
        {
            if (_isDead)
            {
                // After a crash the bird keeps tumbling nose-down until the GameManager freezes time.
                ApplyRotation(downwardAngle, rotationSpeedDown);
                return;
            }

            if (_isIdling)
            {
                UpdateIdleHover();
                return;
            }

            if (_controlEnabled && WasFlapPressed())
            {
                Flap();
            }

            UpdateFlightRotation();
        }

        private void FixedUpdate()
        {
            if (_isIdling)
            {
                return;
            }

            // Clamp falling speed (terminal velocity).
            Vector2 velocity = _rb.linearVelocity;
            if (velocity.y < maxFallSpeed)
            {
                _rb.linearVelocity = new Vector2(velocity.x, maxFallSpeed);
            }
        }

        // ------------------------------------------------------------------
        // Public API used by GameManager
        // ------------------------------------------------------------------

        /// <summary>Puts the bird back at its starting spot, hovering and harmless.</summary>
        public void ResetBird()
        {
            _isDead = false;
            _controlEnabled = false;
            _isIdling = true;
            _idleTime = 0f;
            _idleCenter = startPosition;

            _rb.simulated = false; // no physics while hovering
            _rb.linearVelocity = Vector2.zero;
            _rb.angularVelocity = 0f;

            transform.position = new Vector3(startPosition.x, startPosition.y, 0f);
            transform.rotation = Quaternion.identity;

            _animator.ResetTrigger(FlapTrigger);
            _animator.Play(GlideState, 0, 0f);
        }

        /// <summary>Switches from hovering to real flight: gravity turns on and the bird starts to fall.</summary>
        public void BeginFlight()
        {
            if (_isDead)
            {
                return;
            }

            _isIdling = false;
            _rb.simulated = true;
            _rb.position = transform.position;
            _rb.gravityScale = gravityScale;
            _rb.linearVelocity = Vector2.zero;
        }

        /// <summary>Lets the player flap again.</summary>
        public void EnableControl()
        {
            if (!_isDead)
            {
                _controlEnabled = true;
            }
        }

        /// <summary>Stops the player from flapping (after a crash or when leaving the round).</summary>
        public void DisableControl()
        {
            _controlEnabled = false;
        }

        /// <summary>Gives the bird an upward impulse, plays the wing animation and notifies listeners.</summary>
        public void Flap()
        {
            if (_isDead)
            {
                return;
            }

            if (_isIdling)
            {
                BeginFlight();
            }

            // Setting the velocity directly makes every tap feel identical, regardless of current fall speed.
            _rb.linearVelocity = new Vector2(0f, flapVelocity);
            _animator.SetTrigger(FlapTrigger);
            Flapped?.Invoke();
        }

        // ------------------------------------------------------------------
        // Input
        // ------------------------------------------------------------------

        /// <summary>True on the frame the player presses Space, left-clicks or taps the screen.</summary>
        private static bool WasFlapPressed()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
            {
                return true;
            }

            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame && !IsPointerOverUI())
            {
                return true;
            }

            Touchscreen touch = Touchscreen.current;
            if (touch != null && touch.primaryTouch.press.wasPressedThisFrame)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Prevents a click on a UI button (for example the pause button) from also flapping the bird.
        /// </summary>
        private static bool IsPointerOverUI()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        // ------------------------------------------------------------------
        // Visuals
        // ------------------------------------------------------------------

        private void UpdateIdleHover()
        {
            _idleTime += Time.deltaTime;

            Vector3 position = transform.position;
            position.x = _idleCenter.x;
            position.y = _idleCenter.y + Mathf.Sin(_idleTime * idleBobSpeed) * idleBobHeight;
            transform.position = position;

            float tilt = Mathf.Cos(_idleTime * idleBobSpeed) * idleTiltDegrees;
            transform.rotation = Quaternion.Euler(0f, 0f, tilt);
        }

        private void UpdateFlightRotation()
        {
            float verticalSpeed = _rb.linearVelocity.y;

            if (verticalSpeed > 0.05f)
            {
                // Rising: point the nose up quickly.
                ApplyRotation(upwardAngle, rotationSpeedUp);
            }
            else
            {
                // Falling: tilt further down the faster we fall, up to downwardAngle.
                float target = Mathf.Max(downwardAngle, verticalSpeed * fallTiltMultiplier);
                ApplyRotation(target, rotationSpeedDown);
            }
        }

        /// <summary>Frame-rate independent smooth rotation toward a target Z angle.</summary>
        private void ApplyRotation(float targetZ, float speed)
        {
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetZ);
            float blend = 1f - Mathf.Exp(-speed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, blend);
        }

        // ------------------------------------------------------------------
        // Collisions
        // ------------------------------------------------------------------

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // Ignore collisions while hovering or after we already died.
            if (_isDead || _isIdling)
            {
                return;
            }

            if (collision.collider.CompareTag("Pipe"))
            {
                Die(collision.GetContact(0).point, true);
            }
            else if (collision.collider.CompareTag("Ground"))
            {
                Die(collision.GetContact(0).point, false);
            }
        }

        private void Die(Vector2 hitPoint, bool bounce)
        {
            _isDead = true;
            _controlEnabled = false;
            _isIdling = false;

            if (bounce)
            {
                // A tiny hop up, then gravity takes over - just like the original game.
                _rb.linearVelocity = new Vector2(0f, deathBounceVelocity);
            }

            Hit?.Invoke(hitPoint);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(startPosition, 0.25f);
        }
    }
}
