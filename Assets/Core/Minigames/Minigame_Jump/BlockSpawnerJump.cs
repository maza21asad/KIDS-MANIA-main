using System.Collections.Generic;
using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Generates platform lines and coins just above the camera
    /// and despawns objects that leave the screen at the bottom.
    /// </summary>
    public class BlockSpawnerJump : MonoBehaviour
    {
        #region Inspector -------------------------------------------------------

        [Header("Camera")]
        [Tooltip("Camera that follows the player (orthographic).")]
        public Camera targetCamera;

        [Header("Horizontal Spawn")]
        [Tooltip("Horizontal span (world units) where objects may spawn.")]
        public float horizontalRange = 4f;

        [Header("Vertical Buffers")]
        [Tooltip("Distance above the camera top where new lines start spawning.")]
        public float spawnBuffer = 3f;

        [Tooltip("Distance below the camera bottom where objects get despawned.")]
        public float despawnBuffer = 3f;

        #endregion

        // Stage data
        private List<StageDefinitionJump> stages;
        private readonly Dictionary<StageDefinitionJump, float> nextSpawnY = new();

        #region Initialisation --------------------------------------------------

        /// <summary>Called once by the game manager to provide stage data.</summary>
        public void Initialize(List<StageDefinitionJump> stageDefs)
        {
            stages = stageDefs;
            foreach (var stage in stages)
                nextSpawnY[stage] = stage.minHeight;

            if (!targetCamera) targetCamera = Camera.main;
        }

        #endregion

        #region Unity Callbacks -------------------------------------------------

        private void Update()
        {
            if (stages == null || !targetCamera) return;

            float camHalfHeight = targetCamera.orthographicSize;
            float camTopY = targetCamera.transform.position.y + camHalfHeight;
            float camBottomY = targetCamera.transform.position.y - camHalfHeight;

            SpawnAboveCamera(camTopY + spawnBuffer);
            DespawnBelowCamera(camBottomY - despawnBuffer);
        }

        #endregion

        #region Spawning --------------------------------------------------------

        /// <summary>
        /// Spawns new lines while the next line of each stage is within
        /// the visible threshold (cameraTop + buffer).
        /// </summary>
        private void SpawnAboveCamera(float spawnThresholdY)
        {
            foreach (var stage in stages)
            {
                while (nextSpawnY[stage] < stage.maxHeight &&
                       nextSpawnY[stage] <= spawnThresholdY)
                {
                    SpawnLine(stage, nextSpawnY[stage]);
                    nextSpawnY[stage] += stage.lineSpacing;
                }
            }
        }

        private void SpawnLine(StageDefinitionJump stage, float yPos)
        {
            int platformCount = Random.Range(1, stage.maxPlatformsPerLine + 1);

            for (int i = 0; i < platformCount; i++)
            {
                float x = Random.Range(-horizontalRange, horizontalRange);

                // ----- Platform -----
                GameObject platPrefab = stage.platformPrefabs[
                    Random.Range(0, stage.platformPrefabs.Count)];
                Instantiate(platPrefab, new Vector3(x, yPos, 0f),
                            Quaternion.identity, transform);

                // ----- Coin (chance) -----
                if (stage.coinPrefabs.Count == 0) continue;
                if (Random.value > stage.coinSpawnChance) continue;

                GameObject coinPrefab = stage.coinPrefabs[
                    Random.Range(0, stage.coinPrefabs.Count)];
                GameObject coin = Instantiate(
                    coinPrefab,
                    new Vector3(x, yPos + 0.6f, 0f),
                    Quaternion.identity,
                    transform);

                if (coin.TryGetComponent(out CoinPickup pickup))
                    pickup.goldAmount = Random.Range(stage.minGold, stage.maxGold + 1);
            }
        }

        #endregion

        #region Despawning ------------------------------------------------------

        /// <summary>
        /// Destroys any child object that falls below the despawn threshold.
        /// </summary>
        private void DespawnBelowCamera(float despawnThresholdY)
        {
            // Iterate backwards to avoid collection modification issues
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Transform child = transform.GetChild(i);
                if (child.position.y < despawnThresholdY)
                    Destroy(child.gameObject);
            }
        }

        #endregion
    }
}
