using UnityEngine;
using UnityEngine.EventSystems;

namespace FloppyBird
{
    /// <summary>
    /// Adds a small, bouncy hover / press animation to any UI element with a Graphic.
    /// Uses unscaled time so buttons still feel responsive when the game is paused.
    /// Attach it to a Button (it scales the object it sits on).
    /// </summary>
    public class UIButtonEffects : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [Tooltip("Scale while the mouse is hovering over the button.")]
        [SerializeField] private float hoverScale = 1.07f;

        [Tooltip("Scale while the button is being pressed.")]
        [SerializeField] private float pressScale = 0.94f;

        [Tooltip("Extra Z rotation (degrees) while hovering, for a playful wobble.")]
        [SerializeField] private float hoverTilt = 2.5f;

        [Tooltip("How fast the button animates toward its target scale. Higher = snappier.")]
        [SerializeField] private float animationSpeed = 16f;

        [Tooltip("If true the effect is ignored (for example while the button is disabled).")]
        [SerializeField] private bool effectEnabled = true;

        private Vector3 _baseScale = Vector3.one;
        private Quaternion _baseRotation = Quaternion.identity;
        private float _targetScale = 1f;
        private float _targetTilt;
        private bool _hovered;
        private bool _pressed;
        private bool _initialised;

        private void Awake()
        {
            EnsureInitialised();
        }

        private void EnsureInitialised()
        {
            if (_initialised)
            {
                return;
            }

            _baseScale = transform.localScale;
            _baseRotation = transform.localRotation;
            _targetScale = 1f;
            _initialised = true;
        }

        private void OnEnable()
        {
            // Reset every time the object is re-enabled (e.g. when a panel is shown again).
            _hovered = false;
            _pressed = false;
            _targetScale = 1f;
            _targetTilt = 0f;
        }

        private void OnDisable()
        {
            if (_initialised)
            {
                transform.localScale = _baseScale;
                transform.localRotation = _baseRotation;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hovered = true;
            RefreshTargets();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered = false;
            _pressed = false;
            RefreshTargets();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _pressed = true;
            RefreshTargets();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _pressed = false;
            RefreshTargets();
        }

        private void RefreshTargets()
        {
            if (!effectEnabled)
            {
                _targetScale = 1f;
                _targetTilt = 0f;
                return;
            }

            if (_pressed)
            {
                _targetScale = pressScale;
                _targetTilt = 0f;
            }
            else if (_hovered)
            {
                _targetScale = hoverScale;
                _targetTilt = hoverTilt;
            }
            else
            {
                _targetScale = 1f;
                _targetTilt = 0f;
            }
        }

        private void Update()
        {
            if (!_initialised)
            {
                return;
            }

            // Exponential smoothing: frame-rate independent and always eases to the target.
            float blend = 1f - Mathf.Exp(-animationSpeed * Time.unscaledDeltaTime);

            float current = transform.localScale.x / Mathf.Max(0.0001f, _baseScale.x);
            float next = Mathf.Lerp(current, _targetScale, blend);
            transform.localScale = _baseScale * next;

            float currentTilt = transform.localEulerAngles.z;
            if (currentTilt > 180f)
            {
                currentTilt -= 360f;
            }

            float nextTilt = Mathf.Lerp(currentTilt, _targetTilt, blend);
            transform.localRotation = _baseRotation * Quaternion.Euler(0f, 0f, nextTilt);
        }
    }
}
