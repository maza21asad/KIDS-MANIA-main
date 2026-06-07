using UnityEngine;

namespace PetCareGame
{
    [CreateAssetMenu(fileName = "StageDefinition", menuName = "PetCareGame/Minigame-FoodFlick/Stage Definition")]
    public class StageDefinitionFoodFlick : ScriptableObject
    {
        public float spawnRate = 1.5f;
        public int maxMissed = 5;
        public int scoreThreshold = 10;

        [Header("Prefabs for Stage")]
        public GameObject[] goodFoodPrefabs;
        public GameObject[] badFoodPrefabs;
        public GameObject coinPrefab;

        [Header("Spawn Chances")]
        [Range(0, 1)] public float coinChance = 0.1f;
        [Range(0, 1)] public float badFoodChance = 0.15f;
    }
}
