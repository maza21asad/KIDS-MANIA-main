using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace PetCareGame
{
    public class MinigameFoodFlick : MonoBehaviour
    {
        [Header("Gameplay UI")]
        public TextMeshProUGUI scoreText;
        public TextMeshProUGUI goldText;
        public TextMeshProUGUI missedText;
        public TextMeshProUGUI stageText;     
        public TextMeshProUGUI pointsToNextStageText; 

        [Header("Endgame UI")]
        public GameObject endGamePanel;
        public TextMeshProUGUI finalScoreText;
        public TextMeshProUGUI finalGoldText;
        public Button continueButton;

        [Header("Audio & VFX")]
        public AudioClip winClip;
        public AudioClip loseClip;
        public GameObject winVfx;
        public GameObject loseVfx;

        private int currentScore, currentGold, missedFoods;
        private int currentStageIndex = 0;
        private int currentStageScore = 0;

        public static MinigameFoodFlick Instance { get; private set; }
        public FoodDropSpawner spawner;
        public FoodPlayerController player;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }

            continueButton.onClick.AddListener(OnContinueClicked);
            endGamePanel.SetActive(false);
            SetStage(0);
            UpdateUI();
        }

        public void CollectFood(int points)
        {
            currentScore += points;
            currentStageScore += points;
            CheckGameStatus();
            UpdateUI();
        }

        public void AddGold(int gold)
        {
            currentGold += gold;
            UpdateUI();
        }

        public void MissFood()
        {
            missedFoods++;
            CheckGameStatus();
            UpdateUI();
        }

        private void CheckGameStatus()
        {
            var stage = spawner.stages[currentStageIndex];

            if (currentStageScore >= stage.scoreThreshold)
            {
                if (currentStageIndex < spawner.stages.Count - 1)
                {
                    SetStage(currentStageIndex + 1);
                }
                else
                {
                    GameOver(true);
                }
            }
            else if (missedFoods >= stage.maxMissed)
            {
                GameOver(false);
            }
        }

        private void SetStage(int index)
        {
            currentStageIndex = index;
            currentStageScore = 0;
            spawner.SetStage(currentStageIndex);

            if (stageText != null)
                stageText.text = $"{currentStageIndex + 1}";
        }

        private void GameOver(bool win)
        {
            player.enabled = false;
            spawner.StopAllCoroutines();

            finalScoreText.text = $"{currentScore}";
            finalGoldText.text = $"{currentGold}";
            endGamePanel.SetActive(true);

            AudioManager.Singleton.PlayAudio(win ? winClip : loseClip, "vfx");
            if (winVfx && loseVfx)
                Instantiate(win ? winVfx : loseVfx, player.transform.position, Quaternion.identity);

            PlayerSave.AddCoin("GO", currentGold);
            PlayerSave.SetBestScore("FoodFlick", currentScore);
        }

        private void UpdateUI()
        {
            scoreText.text = $"{currentScore}";
            goldText.text = $"{currentGold}";
            missedText.text = $"{missedFoods}/{spawner.stages[currentStageIndex].maxMissed}";

            int pointsToNext = spawner.stages[currentStageIndex].scoreThreshold - currentStageScore;
            pointsToNextStageText.text = $"{pointsToNext}/{spawner.stages[currentStageIndex].scoreThreshold}";
        }

        private void OnContinueClicked()
        {
            LoadingManager.Singleton.StartLoadSceneWithLoadingScreen("Home");
        }
    }
}
