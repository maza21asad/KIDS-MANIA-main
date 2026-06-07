using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

#if UNITY_ADS
using UnityEngine.Advertisements;                     // Legacy 4.x
#endif

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace PetCareGame.Monetization
{
    /// <summary>
    /// Reward-video handler using Advertisement (Legacy 4.x) with the new
    /// Initialize → Load → Show workflow and daily-limit control.
    /// </summary>
    public class UIRewardAd : MonoBehaviour
#if UNITY_ADS
                              , IUnityAdsInitializationListener
                              , IUnityAdsLoadListener
                              , IUnityAdsShowListener
#endif
    {
        [Header("Reward (Local Currency)")]
        public string currencyId = "GO";
        public int rewardAmount = 50;
        public int dailyLimit = 5;

        [Header("Game UI")]
        public TextMeshProUGUI dailyLimitvalue;
        public GameObject RewardPopup;
        public Image rewardIcon;
        public TextMeshProUGUI rewardAmountText;

        [Header("Unity Ads IDs")]
#if UNITY_ANDROID
        [Tooltip("Game ID (Dashboard)")]
        public string gameId = "YOUR_ANDROID_GAME_ID";
        [Tooltip("Placement ID (Dashboard)")]
        public string placementId = "Rewarded_Android";
#elif UNITY_IOS
        public string gameId = "YOUR_IOS_GAME_ID";
        public string placementId = "Rewarded_iOS";
#else
        public string gameId = "unsupported";
        public string placementId = "rewardedVideo";
#endif

        [Header("UI")]
        public Button watchButton;

        /* ---------- persistence ---------- */
        private const string DATE_KEY = "ADS_REWARD_DATE";
        private const string COUNT_KEY = "ADS_REWARD_COUNT";

        #region Unity Lifecycle -----------------------------------------------

        private void Start()
        {
            watchButton.interactable = false;
            watchButton.onClick.AddListener(OnWatchPressed);

#if UNITY_ADS
            // Init SDK
            Advertisement.Initialize(gameId, testMode: true, this);
#else
            Debug.LogWarning("[Ads] Unity Ads package not installed. Install 'Advertisement Legacy' from Package Manager.");
#endif
        }

        #endregion

        #region Initialization Listener ---------------------------------------

#if UNITY_ADS
        public void OnInitializationComplete()
        {
            Debug.Log("[Ads] Initialization complete");
            LoadAd();                
        }

        public void OnInitializationFailed(UnityAdsInitializationError error, string message) =>
            Debug.LogError($"[Ads] Init failed: {error} – {message}");
#endif

        #endregion

        #region Load / Show ----------------------------------------------------

#if UNITY_ADS
        private void LoadAd()
        {
            Advertisement.Load(placementId, this);
        }

        public void OnUnityAdsAdLoaded(string id)
        {
            Debug.Log("[Ads] Loaded");
            RefreshButton();        
        }

        public void OnUnityAdsFailedToLoad(string id, UnityAdsLoadError error, string message)
        {
            Debug.LogWarning($"[Ads] Load failed: {error} – {message}");
            RefreshButton();
        }
#endif

        private void OnWatchPressed()
        {
#if UNITY_ADS
            watchButton.interactable = false; 
            Advertisement.Show(placementId, this);
#else
            Debug.LogWarning("[Ads] Unity Ads not available. Install 'Advertisement Legacy' package.");
#endif
        }

#if UNITY_ADS
        public void OnUnityAdsShowComplete(string id, UnityAdsShowCompletionState state)
        {
            if (state == UnityAdsShowCompletionState.COMPLETED)
            {
                RewardPopup.SetActive(true);
                rewardIcon.sprite = GameInstance.Instance.GetCurrencyIconById(currencyId);
                rewardAmountText.text = rewardAmount.ToString();
                PlayerSave.AddCoin(currencyId, rewardAmount);
                IncrementCounter();
                UpdateDailyCounterUI();
            }
            LoadAd();          
        }

        public void OnUnityAdsShowFailure(string id, UnityAdsShowError error, string message)
        {
            Debug.LogWarning($"[Ads] Show error: {error} – {message}");
            RefreshButton();
        }

        public void OnUnityAdsShowStart(string id) { }
        public void OnUnityAdsShowClick(string id) { }
#endif

        #endregion

        #region Daily-Limit Helpers -------------------------------------------

        private void RefreshButton()
        {
            (DateTime day, int count) = LoadCounter();
            bool canWatch = day.Date != DateTime.UtcNow.Date || count < dailyLimit;
#if UNITY_ADS
            watchButton.interactable = canWatch && Advertisement.isInitialized;
#else
            watchButton.interactable = false;
#endif

            UpdateDailyCounterUI();
        }


        private static (DateTime, int) LoadCounter()
        {
            string raw = PlayerSave.GetString(DATE_KEY, "");
            int cnt = PlayerSave.GetInt(COUNT_KEY, 0);
            DateTime d = DateTime.TryParse(raw, out var tmp) ? tmp : DateTime.MinValue;
            return (d, cnt);
        }

        private static void IncrementCounter()
        {
            (DateTime day, int cnt) = LoadCounter();
            if (day.Date != DateTime.UtcNow.Date)
            {
                day = DateTime.UtcNow;
                cnt = 0;
            }
            cnt++;
            PlayerSave.SetString(DATE_KEY, day.ToString("u"));
            PlayerSave.SetInt(COUNT_KEY, cnt);
        }

        private void UpdateDailyCounterUI()
        {
            (DateTime day, int count) = LoadCounter();
            if (day.Date != DateTime.UtcNow.Date)
                count = 0;

            int remaining = Mathf.Max(0, dailyLimit - count);
            dailyLimitvalue.text = remaining.ToString();
        }


        #endregion

#if UNITY_EDITOR
        [CustomEditor(typeof(UIRewardAd))]
        private class UIRewardAdEditor : Editor
        {
            public override void OnInspectorGUI()
            {
                DrawDefaultInspector();
                EditorGUILayout.HelpBox(
                    "• Enter the Game ID and Placement ID obtained from the Dashboard.\n" +
                    "• Test Mode is enabled – uncheck before release.",
                    MessageType.Info);
            }
        }
#endif
    }
}
