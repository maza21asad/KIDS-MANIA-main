using Match3;
using System;
using System.Collections;
using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Controls flow for the Gem Hunter minigame, managing pet spawning,
    /// stage tracking, and end-of-game handling.
    /// </summary>
    public class MinigameGemHunter : MonoBehaviour
    {
        [Header("Character")]
        [Tooltip("Transform where the pet character will be spawned.")]
        public Transform characterContainer;

        [Header("End Stage UI")]
        public GameObject endStageObj;

        [Header("End Game UI")]
        [Tooltip("Prefab for the end game popup.")]
        public EndGamePopup endGamePopupPrefab;
        [Tooltip("Transform container for instantiating end game UI.")]
        public Transform endGameContainer;

        [Header("Stage Settings")]
        [Tooltip("Stages configuration for the minigame.")]
        public StagesGemHunter[] gameStages;

        public static MinigameGemHunter Instance;
        private string currentSceneName;
        private int currentStageIndex;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            InstantiatePetModel();
            currentSceneName = LoadingManager.Singleton.GetCurrentSceneName();
            currentStageIndex = GetStageIndexFromScene(currentSceneName);
            var handlers = UnityEngine.Object.FindObjectsOfType<Match3.UIHandler>();
            foreach (var handler in handlers)
            {
                handler.overrideEndGameUI = true;
            }
        }

        /// <summary>
        /// Spawns the current pet model in the scene.
        /// </summary>
        public void InstantiatePetModel()
        {
            GameInstance.Instance.InstantiatePetModel(characterContainer);
        }

        /// <summary>
        /// Called when the player wins the current stage.
        /// </summary>
        public void WinStage(int finalScore)
        {
            var stage = gameStages[currentStageIndex].stageDefinition;

            if (currentStageIndex >= gameStages.Length - 1)
            {
                ShowEndGamePopup(finalScore, stage.winCurrencyId, stage.winCurrencyAmount, true);
            }
            else
            {
                StartCoroutine(LoadNextStageWithDelay());
            }
        }

        /// <summary>
        /// Called when the player loses the current stage.
        /// </summary>
        public void LoseStage(int finalScore)
        {
            var stage = gameStages[currentStageIndex].stageDefinition;
            ShowEndGamePopup(finalScore, stage.loseCurrencyId, stage.loseCurrencyAmount, false);
        }

        /// <summary>
        /// Loads the next stage after a short delay.
        /// </summary>
        private IEnumerator LoadNextStageWithDelay()
        {
            endStageObj.SetActive(true);
            yield return new WaitForSeconds(2f);
            currentStageIndex++;
            LoadingManager.Singleton.StartLoadSceneWithLoadingScreen(gameStages[currentStageIndex].stageDefinition.sceneName);
            StartCoroutine(FindUIHandler());
            endStageObj.SetActive(false);
        }

        /// <summary>
        /// Coroutine to locate the new UIHandler after the scene has been loaded.
        /// </summary>
        public IEnumerator FindUIHandler()
        {
            yield return new WaitUntil(() => Match3.UIHandler.Instance != null);
            var handlers = UnityEngine.Object.FindObjectsOfType<Match3.UIHandler>();
            Match3.UIHandler.Instance.overrideEndGameUI = true;
        }

        /// <summary>
        /// Instantiates and configures the end game popup UI.
        /// </summary>
        private void ShowEndGamePopup(int score, string currencyId, int currencyAmount, bool isWin)
        {
            var popup = Instantiate(endGamePopupPrefab, endGameContainer);
            popup.Initialize(score, currencyId, currencyAmount, isWin, "GemHunter");
        }

        /// <summary>
        /// Determines the current stage index based on the loaded scene.
        /// </summary>
        private int GetStageIndexFromScene(string sceneName)
        {
            for (int i = 0; i < gameStages.Length; i++)
            {
                if (gameStages[i].stageDefinition.sceneName == sceneName)
                    return i;
            }
            return 0; // fallback
        }
    }

    [System.Serializable]
    public struct StagesGemHunter
    {
        public int stageIndex;
        public StageDefinitionGemHunter stageDefinition;
    }

    [System.Serializable]
    public struct StageDefinitionGemHunter
    {
        public string sceneName;

        [Header("Rewards on Win")]
        public string winCurrencyId;
        public int winCurrencyAmount;

        [Header("Rewards on Lose")]
        public string loseCurrencyId;
        public int loseCurrencyAmount;
    }
}
