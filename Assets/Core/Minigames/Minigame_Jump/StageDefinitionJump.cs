using System.Collections.Generic;
using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Describes a vertical stage (height band) and the spawning rules
    /// for both platforms and coins.
    /// </summary>
    [CreateAssetMenu(
        fileName = "StageDefinition",
        menuName = "PetCareGame/Minigame-Jump/Stage Definition")]
    public class StageDefinitionJump : ScriptableObject
    {
        [Header("Height Range")]
        [Tooltip("Minimum world‑space Y (inclusive) for this stage.")]
        public float minHeight = 0f;

        [Tooltip("Maximum world‑space Y (exclusive) for this stage.")]
        public float maxHeight = 100f;

        [Header("Visuals")]
        [Tooltip("Skybox/background color when the player is inside this stage.")]
        public Color stageColor = Color.cyan;

        [Header("Platform Prefabs")]
        [Tooltip("Platform prefabs that can spawn in this stage.")]
        public List<GameObject> platformPrefabs = new();

        [Header("Coin Prefabs")]
        [Tooltip("Coin prefabs that can spawn in this stage.")]
        public List<GameObject> coinPrefabs = new();

        [Header("Generation Rules")]
        [Tooltip("Vertical distance (world units) between consecutive platform lines.")]
        public float lineSpacing = 2f;

        [Tooltip("Maximum number of platforms that can spawn in the same line.")]
        [Range(1, 5)]
        public int maxPlatformsPerLine = 3;

        [Header("Coin Rules")]
        [Tooltip("Chance (0‑1) that a coin spawns for each platform in the line.")]
        [Range(0f, 1f)]
        public float coinSpawnChance = 0.5f;

        [Tooltip("Minimum gold value a coin from this stage can grant.")]
        public int minGold = 1;

        [Tooltip("Maximum gold value a coin from this stage can grant.")]
        public int maxGold = 1;
    }
}
