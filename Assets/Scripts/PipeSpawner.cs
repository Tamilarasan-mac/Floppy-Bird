using System;
using System.Collections.Generic;
using UnityEngine;

namespace FloppyBird
{
    /// <summary>
    /// Creates pipe pairs at a steady rhythm, chooses a random gap height for each one and
    /// forwards their "passed" events to the GameManager.
    ///
    /// The spawner never touches the score itself - it just raises <see cref="PipePassed"/>.
    /// </summary>
    public class PipeSpawner : MonoBehaviour
    {
        [Header("Prefab")]
        [Tooltip("The pipe pair prefab (Assets/Prefabs/Pipe.prefab).")]
        [SerializeField] private Pipe pipePrefab;

        [Header("Timing & Speed")]
        [Tooltip("Seconds between two pipe pairs. Lower = harder.")]
        [SerializeField] private float spawnInterval = 1.35f;

        [Tooltip("How fast pipes slide to the left (world units / second).")]
        [SerializeField] private float pipeSpeed = 2.6f;

        [Header("Gap")]
        [Tooltip("Vertical opening between the top and bottom pipe (world units). Bird is about 0.44 tall.")]
        [SerializeField] private float gapSize = 2.65f;

        [Tooltip("Lowest allowed Y for the centre of the gap.")]
        [SerializeField] private float minGapY = -1.05f;

        [Tooltip("Highest allowed Y for the centre of the gap.")]
        [SerializeField] private float maxGapY = 2.35f;

        [Tooltip("Maximum vertical difference between two consecutive gaps, so the next pipe is always reachable.")]
        [SerializeField] private float maxGapShift = 1.45f;

        [Header("Screen bounds")]
        [Tooltip("Margin (world units) to the right of the camera edge where pipes appear.")]
        [SerializeField] private float spawnMargin = 1.7f;

        [Tooltip("Distance (world units) past the left camera edge before a pipe is destroyed.")]
        [SerializeField] private float destroyMargin = 2.4f;

        [Header("References")]
        [Tooltip("Camera used to find the left/right screen edges. Leave empty to use Camera.main.")]
        [SerializeField] private Camera worldCamera;

        private readonly List<Pipe> _activePipes = new List<Pipe>();
        private bool _spawning;
        private float _spawnTimer;
        private float _spawnX;
        private float _destroyX;
        private float _lastGapY;

        /// <summary>Raised once for every pipe the bird flies through.</summary>
        public event Action<Pipe> PipePassed;

        /// <summary>Number of pipes currently alive in the scene (handy for debugging / tests).</summary>
        public int ActivePipeCount => _activePipes.Count;

        /// <summary>True while pipes are being spawned.</summary>
        public bool IsSpawning => _spawning;

        private void Awake()
        {
            if (worldCamera == null)
            {
                worldCamera = Camera.main;
            }

            RecalculateBounds();
        }

        /// <summary>Recomputes where pipes appear and disappear based on the camera's current size.</summary>
        public void RecalculateBounds()
        {
            if (worldCamera == null)
            {
                _spawnX = 4.5f;
                _destroyX = -5.2f;
                return;
            }

            float halfHeight = worldCamera.orthographicSize;
            float halfWidth = halfHeight * worldCamera.aspect;
            float centerX = worldCamera.transform.position.x;

            _spawnX = centerX + halfWidth + spawnMargin;
            _destroyX = centerX - halfWidth - destroyMargin;
        }

        /// <summary>Starts spawning pipes. The first pipe appears immediately at the right screen edge.</summary>
        public void StartSpawning()
        {
            RecalculateBounds();
            _spawning = true;
            _spawnTimer = 0f;
            _lastGapY = Mathf.Clamp(0.4f, minGapY, maxGapY);
        }

        /// <summary>Stops spawning and freezes every pipe currently on screen (used when the bird dies).</summary>
        public void StopSpawning()
        {
            _spawning = false;

            for (int i = 0; i < _activePipes.Count; i++)
            {
                if (_activePipes[i] != null)
                {
                    _activePipes[i].SetMoving(false);
                }
            }
        }

        /// <summary>Destroys every pipe in the scene. Used on restart / going back to the menu.</summary>
        public void ClearPipes()
        {
            _spawning = false;

            for (int i = 0; i < _activePipes.Count; i++)
            {
                if (_activePipes[i] != null)
                {
                    Destroy(_activePipes[i].gameObject);
                }
            }

            _activePipes.Clear();
        }

        private void Update()
        {
            // Remove references to pipes that destroyed themselves after leaving the screen.
            for (int i = _activePipes.Count - 1; i >= 0; i--)
            {
                if (_activePipes[i] == null)
                {
                    _activePipes.RemoveAt(i);
                }
            }

            if (!_spawning)
            {
                return;
            }

            _spawnTimer -= Time.deltaTime;

            // "while" (not "if") keeps the rhythm correct even if a frame was long.
            while (_spawnTimer <= 0f)
            {
                SpawnPipe();
                _spawnTimer += Mathf.Max(0.05f, spawnInterval);
            }
        }

        private void SpawnPipe()
        {
            if (pipePrefab == null)
            {
                Debug.LogWarning("PipeSpawner: no pipe prefab assigned.", this);
                return;
            }

            float gapY = PickGapY();
            _lastGapY = gapY;

            Pipe pipe = Instantiate(pipePrefab, new Vector3(_spawnX, 0f, 0f), Quaternion.identity, transform);
            pipe.Initialize(gapY, gapSize, pipeSpeed, _destroyX);
            pipe.Passed += HandlePipePassed;
            _activePipes.Add(pipe);
        }

        /// <summary>Random next gap centre, limited so it is never too far from the previous gap.</summary>
        private float PickGapY()
        {
            float smallest = Mathf.Max(minGapY, _lastGapY - maxGapShift);
            float largest = Mathf.Min(maxGapY, _lastGapY + maxGapShift);

            if (smallest >= largest - 0.01f)
            {
                return Mathf.Clamp(_lastGapY, minGapY, maxGapY);
            }

            return UnityEngine.Random.Range(smallest, largest);
        }

        private void HandlePipePassed(Pipe pipe)
        {
            PipePassed?.Invoke(pipe);
        }
    }
}
