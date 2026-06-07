using UnityEngine;
using System.Collections.Generic;
using System.Collections;

namespace PetCareGame
{
    public class FoodDropSpawner : MonoBehaviour
    {
        [Header("Stage Definitions")]
        public List<StageDefinitionFoodFlick> stages;

        [Header("Spawn Settings")]
        public float spawnRangeX = 3f;

        private int currentStageIndex = 0;
        private StageDefinitionFoodFlick currentStage;

        private void Start()
        {
            SetStage(0);
        }

        public void SetStage(int index)
        {
            if (index >= stages.Count) return;

            currentStageIndex = index;
            currentStage = stages[currentStageIndex];

            StopAllCoroutines();
            StartCoroutine(SpawnRoutine());
        }

        private IEnumerator SpawnRoutine()
        {
            while (true)
            {
                SpawnRandomItem();
                yield return new WaitForSeconds(currentStage.spawnRate);
            }
        }

        private void SpawnRandomItem()
        {
            Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), transform.position.y, 0f);
            float chance = Random.value;

            GameObject prefabToSpawn;

            if (chance <= currentStage.coinChance)
                prefabToSpawn = currentStage.coinPrefab;
            else if (chance <= currentStage.coinChance + currentStage.badFoodChance)
                prefabToSpawn = currentStage.badFoodPrefabs[Random.Range(0, currentStage.badFoodPrefabs.Length)];
            else
                prefabToSpawn = currentStage.goodFoodPrefabs[Random.Range(0, currentStage.goodFoodPrefabs.Length)];

            Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        }
    }
}
