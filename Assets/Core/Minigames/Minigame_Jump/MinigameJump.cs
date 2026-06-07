using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame
{
    /// <summary>Controls score, gold, win / lose flow and UI.</summary>
    public class MinigameJump : MonoBehaviour
    {
        [Header("Stage Settings")]
        public List<StageDefinitionJump> stages = new();

        [Header("Gameplay")]
        public float finalHeight = 800f;

        [Header("References")]
        public JumpPlayerController player;
        public BlockSpawnerJump spawner;

        [Header("Gameplay UI")]
        public TextMeshProUGUI scoreText;
        public TextMeshProUGUI goldText;

        [Header("EndGame UI")]
        public TextMeshProUGUI finalScoreText;
        public TextMeshProUGUI finalGoldText;
        public Button continueButton;
        public GameObject endGameObj;
        public string rewardCurrencyId = "GO";

        [Header("Feedback")]
        public AudioClip winSfx;
        public AudioClip loseSfx;
        public GameObject winVfxPrefab;
        public GameObject loseVfxPrefab;

        /* ------------------------------------------------------------------ */
        private int sessionGold;
        private float sessionScore;

        public static MinigameJump Instance { get; private set; }

        #region Unity ----------------------------------------------------------

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }

            spawner.Initialize(stages);
            endGameObj.SetActive(false);
            continueButton.onClick.AddListener(OnContinueClicked);
        }

        private void Update()
        {
            UpdateScoreUI();

            if (player.transform.position.y >= finalHeight)
                Finish(true);
        }

        #endregion

        #region Public API ------------------------------------------------------

        public void AddGold(int amount)
        {
            sessionGold += amount;
            goldText.text = $"GOLD: {sessionGold}";
        }

        #endregion

        #region Helpers ---------------------------------------------------------

        private void UpdateScoreUI()
        {
            sessionScore = Mathf.Max(sessionScore, player.transform.position.y);
            scoreText.text = $"SCORE: {Mathf.FloorToInt(sessionScore)}";
        }

        /// <summary>Called by DeadZoneController or height goal.</summary>
        public void Finish(bool win)
        {
            enabled = false;
            player.enabled = false;

            finalScoreText.text = $"{Mathf.FloorToInt(sessionScore)}";
            finalGoldText.text = $"{sessionGold}";
            endGameObj.SetActive(true);

            /* feedback ------------------------------------------------------ */
            if (win)
            {
                if (winVfxPrefab) Instantiate(winVfxPrefab, player.transform.position, Quaternion.identity);
                AudioManager.Singleton?.PlayAudio(winSfx, "vfx");
            }
            else
            {
                if (loseVfxPrefab) Instantiate(loseVfxPrefab, player.transform.position, Quaternion.identity);
                AudioManager.Singleton?.PlayAudio(loseSfx, "vfx");
            }

            PlayerSave.SetBestScore("JumpSky", Mathf.FloorToInt(sessionScore));
            PlayerSave.AddCoin(rewardCurrencyId, sessionGold);
        }

        private void OnContinueClicked() =>
            LoadingManager.Singleton.StartLoadSceneWithLoadingScreen("Home");

        #endregion
    }
}
