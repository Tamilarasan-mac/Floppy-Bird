using UnityEngine;

namespace FloppyBird
{
    /// <summary>
    /// Sits on the thin trigger collider inside every pipe pair. When the bird flies through
    /// the gap it tells the parent <see cref="Pipe"/> that it has been passed.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ScoreTrigger : MonoBehaviour
    {
        [Tooltip("The pipe this trigger belongs to. Wired by the Pipe itself in Awake and in the Pipe prefab.")]
        [SerializeField] private Pipe _pipe;

        /// <summary>Called by the Pipe (and by the editor builder) to connect this trigger to its pipe.</summary>
        public void SetPipe(Pipe pipe)
        {
            _pipe = pipe;
        }

        private void Reset()
        {
            // Runs in the editor when the component is first added: make sure it is a trigger.
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_pipe != null && other.CompareTag("Bird"))
            {
                _pipe.NotifyPassed();
            }
        }
    }
}
