using UnityEngine;
using TMPro;

namespace PetCareGame
{
    /// <summary>
    /// Manages Flappy mini-game state, scoring and UI.
    /// </summary>
    public class MiniGameFlappy : MonoBehaviour
    {
        public static MiniGameFlappy Instance { get; private set; }

        [Header("Game UI")]
        public GameObject startObject;
        public TextMeshProUGUI scoreText;
        public EndGamePopup endGamePopup;
        public AudioClip scoreSfx;
        public string rewardCurrencyId = "GO";

        [Header("References")]
        public FlappyPlayerController player;
        public Transform petContainer;

        [HideInInspector] public bool started = false;
        private int score = 0;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }

            GameInstance.Instance?.InstantiatePetModel(petContainer);

            score = 0;
            started = false;
            scoreText.text = score.ToString();
            endGamePopup.gameObject.SetActive(false);
            startObject.SetActive(true);
        }

        public void StartGame()
        {
            started = true;
            startObject.SetActive(false);
        }

        public void AddScore(int amount)
        {
            score += amount;
            scoreText.text = score.ToString();
            AudioManager.Singleton?.PlayAudio(scoreSfx, "ui");
        }

        public void GameOver(bool won)
        {
            endGamePopup.gameObject.SetActive(true);
            endGamePopup.Initialize(score, rewardCurrencyId, score, won, "FlappyGame");   
        }

        public void Restart()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }

        public void Exit()
        {
            LoadingManager.Singleton.StartLoadSceneWithLoadingScreen("Home");
        }
    }
}
