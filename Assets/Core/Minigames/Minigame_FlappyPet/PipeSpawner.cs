using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Handles the timed spawning of pipe obstacles with increasing difficulty.
    /// </summary>
    public class PipeSpawner : MonoBehaviour
    {
        [Header("Pipe Settings")]
        [Tooltip("Prefab of the pipe obstacle.")]
        public GameObject pipePrefab;

        [Tooltip("Initial time interval between pipe spawns.")]
        public float initialSpawnInterval = 1.2f;

        [Tooltip("Initial horizontal move speed of the pipes.")]
        public float initialPipeSpeed = 3.5f;

        [Tooltip("Maximum vertical offset for the pipe spawn position.")]
        public float pipeSpawnYVariation = 2f;

        [Tooltip("Base Y position for spawning pipes.")]
        public float pipeSpawnYCenter = 0f;

        [Header("Difficulty Scaling")]
        [Tooltip("Time between speed increases.")]
        public float speedIncreaseInterval = 10f;

        [Tooltip("Amount to increase pipe speed each interval.")]
        public float pipeSpeedIncrement = 0.5f;

        [Tooltip("Time between spawn interval reductions.")]
        public float spawnRateIncreaseInterval = 12f;

        [Tooltip("Amount to reduce spawn interval each time.")]
        public float spawnIntervalReduction = 0.1f;

        private float spawnTimer;
        private float speedTimer;
        private float intervalTimer;
        private float currentSpawnInterval;
        private float currentPipeSpeed;

        private void Start()
        {
            currentSpawnInterval = initialSpawnInterval;
            currentPipeSpeed = initialPipeSpeed;
        }

        private void Update()
        {
            if (!MiniGameFlappy.Instance.started) return;

            // Spawn pipes
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= currentSpawnInterval)
            {
                spawnTimer = 0f;
                float yOffset = pipeSpawnYCenter + Random.Range(-pipeSpawnYVariation, pipeSpawnYVariation);
                var pipe = Instantiate(pipePrefab, new Vector3(transform.position.x, yOffset, 0), Quaternion.identity);
                pipe.GetComponent<PipeMoveLeft>().speed = currentPipeSpeed;
            }

            // Increase speed
            speedTimer += Time.deltaTime;
            if (speedTimer >= speedIncreaseInterval)
            {
                speedTimer = 0f;
                currentPipeSpeed += pipeSpeedIncrement;
            }

            // Reduce interval
            intervalTimer += Time.deltaTime;
            if (intervalTimer >= spawnRateIncreaseInterval)
            {
                intervalTimer = 0f;
                currentSpawnInterval = Mathf.Max(0.5f, currentSpawnInterval - spawnIntervalReduction);
            }
        }
    }
}
