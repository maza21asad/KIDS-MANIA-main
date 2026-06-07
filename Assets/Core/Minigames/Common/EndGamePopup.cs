using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace PetCareGame
{
    /// <summary>
    /// Modular popup for handling end-of-minigame screens with reward and score display.
    /// Supports win/lose state, best score tracking, and home navigation.
    /// </summary>
    public class EndGamePopup : MonoBehaviour
    {
        [Header("UI Elements")]
        [Tooltip("Displays the player's final score.")]
        public TextMeshProUGUI scoreText;

        [Tooltip("Displays the amount of reward earned.")]
        public TextMeshProUGUI rewardAmountText;

        [Tooltip("Displays the icon of the rewarded currency.")]
        public Image rewardIcon;

        [Tooltip("Button to return to the main menu.")]
        public Button returnHomeButton;

        [Header("Display Objects")]
        [Tooltip("Objects to show on win.")]
        public GameObject[] winVisuals;

        [Tooltip("Objects to show on loss.")]
        public GameObject[] loseVisuals;

        [Tooltip("Objects to show for regular best score.")]
        public GameObject[] bestScoreVisuals;

        [Tooltip("Objects to show when new best score is achieved.")]
        public GameObject[] newBestScoreVisuals;

        [Tooltip("Displays the previous best score.")]
        public TextMeshProUGUI bestScoreText;

        [Header("Navigation")]
        [Tooltip("Scene name for returning to the home menu.")]
        public string homeSceneName = "Home";

        private int scoreValue;
        private string rewardCurrencyId;
        private int rewardCurrencyAmount;
        private bool isWin;
        private bool isNewHighScore;

        private void Start()
        {
            if (returnHomeButton != null)
                returnHomeButton.onClick.AddListener(OnReturnHomeClicked);
        }

        /// <summary>
        /// Sets up the end-game popup with provided data.
        /// </summary>
        /// <param name="finalScore">The final score of the player.</param>
        /// <param name="currencyId">The ID of the rewarded currency.</param>
        /// <param name="currencyAmount">The amount of reward currency.</param>
        /// <param name="won">Whether the game was won or lost.</param>
        /// <param name="gameId">The identifier of the minigame for score tracking.</param>
        public void Initialize(int finalScore, string currencyId, int currencyAmount, bool won, string gameId)
        {
            scoreValue = finalScore;
            rewardCurrencyId = currencyId;
            rewardCurrencyAmount = currencyAmount;
            isWin = won;

            isNewHighScore = PlayerSave.GetBestScore(gameId) < scoreValue;
            if (isNewHighScore)
            {
                PlayerSave.SetBestScore(gameId, scoreValue);
            }

            if (scoreText) scoreText.text = scoreValue.ToString();
            if (rewardAmountText) rewardAmountText.text = rewardCurrencyAmount.ToString();
            if (rewardIcon) rewardIcon.sprite = GameInstance.Instance.GetCurrencyIconById(rewardCurrencyId);
            if (bestScoreText) bestScoreText.text = PlayerSave.GetBestScore(gameId).ToString();

            ApplyEndGameEffects();
        }

        /// <summary>
        /// Applies visual effects and rewards based on game outcome.
        /// </summary>
        private void ApplyEndGameEffects()
        {
            PlayerSave.AddCoin(rewardCurrencyId, rewardCurrencyAmount);

            ToggleVisuals(winVisuals, isWin);
            ToggleVisuals(loseVisuals, !isWin);
            ToggleVisuals(bestScoreVisuals, !isNewHighScore);
            ToggleVisuals(newBestScoreVisuals, isNewHighScore);
        }

        /// <summary>
        /// Activates or deactivates a list of GameObjects.
        /// </summary>
        private void ToggleVisuals(GameObject[] visuals, bool active)
        {
            foreach (var go in visuals)
            {
                if (go != null) go.SetActive(active);
            }
        }

        /// <summary>
        /// Handles the return to home scene logic.
        /// </summary>
        private void OnReturnHomeClicked()
        {
            LoadingManager.Singleton.StartLoadSceneWithLoadingScreen(homeSceneName);
            Destroy(transform.root.gameObject);
        }
    }
}
