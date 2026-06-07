using DentedPixel; // LeanTween
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame
{
    /// <summary>
    /// Central controller for the Home scene.<br/>
    /// • First‑time flow (nickname + pet).<br/>
    /// • Scenario navigation with fully‑synchronised slide animations.<br/>
    /// • Generic helper to animate any two‑panel transition.<br/>
    /// • Global <see cref="OpenMenu(string)"/> for contextual game menus
    ///   (fridge, shop, etc.).<br/>
    /// All motion is GC‑free via LeanTween.
    /// </summary>
    public class UIMainMenu : MonoBehaviour
    {
        #region Inspector -------------------------------------------------------

        /* ---------- Root Menus ---------- */
        [Header("Root Menus")]
        public GameObject uiNewPlayer;
        public GameObject uiGame;

        /* ---------- New‑Player Flow ---------- */
        [Header("New‑Player Flow")]
        public GameObject startMenu;
        public GameObject selectMenu;
        public Button startGameBtn;
        public TMP_InputField nicknameInput;
        public PetEntry petEntryPrefab;
        public Transform petEntryContainer;
        public Button confirmBtn;

        /* ---------- Gameplay HUD ---------- */
        [Header("HUD (Gameplay)")]
        public TextMeshProUGUI petNickname;
        public TextMeshProUGUI level;
        public Image levelProgress;
        public float fillTweenDuration = 0.4f;

        [Header("Pet model container")]
        public Transform petModelContainer;
   
        /* ---------- Game Menus ---------- */
        [Header("In‑Game Menus")]
        [Tooltip("Panel shown when opening the fridge.")]
        public GameObject uiFridge;
        [Tooltip("Panel shown when opening the food shop.")]
        public GameObject uiFoodShop;
        [Tooltip("Panel shown when opening the settings.")]
        public GameObject uiSettings;
        [Tooltip("Panel shown when opening the closet.")]
        public GameObject uiCloset;
        [Tooltip("Panel shown when opening the closet.")]
        public GameObject uiClothesShop;
        [Tooltip("Panel shown when opening the closet.")]
        public GameObject uiBed;
        [Tooltip("Panel shown when opening the minigames.")]
        public GameObject uiMinigames;
        // Add more menu panels here and reference them in OpenMenu()

        /* ---------- Scenarios ---------- */
        [Header("Scenarios")]
        public Button nextSceneBtn;
        public Button prevSceneBtn;
        public TextMeshProUGUI sceneNameLabel;
        [Tooltip("All available scenes. sceneId must be unique.")]
        public List<GameScene> scenes = new();
        [Tooltip("Parent that receives the instantiated background prefab.")]
        public Transform sceneBgContainer;
        [Tooltip("Parent that receives the instantiated options prefab.")]
        public Transform sceneOptionContainer;

        private PetModel petModel;
        #endregion

        #region Runtime fields --------------------------------------------------

        public int currentSceneId;
        private GameObject currentBg;
        private GameObject currentOpt;

        private int selectedPetId = -1;
        private readonly List<PetEntry> spawnedEntries = new();

        private const float SceneTweenDur = 0.35f;
        private bool sceneTweenRunning;

        private readonly Dictionary<string, GameObject> menuMap = new();

        public static UIMainMenu Instance { get; private set; }

        #endregion

        #region Unity Lifecycle -----------------------------------------------

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }

            /* Button hooks */
            startGameBtn.onClick.AddListener(OnStartGamePressed);
            nicknameInput.onValueChanged.AddListener(OnNicknameChanged);
            confirmBtn.onClick.AddListener(OnConfirmPressed);
            confirmBtn.interactable = false;

            nextSceneBtn.onClick.AddListener(() => ChangeScene(+1));
            prevSceneBtn.onClick.AddListener(() => ChangeScene(-1));

            /* Register in‑game menus */
            menuMap.Add("fridge", uiFridge);
            menuMap.Add("shop", uiFoodShop);
            menuMap.Add("settings",uiSettings);
            menuMap.Add("closet",uiCloset);
            menuMap.Add("clothes_shop", uiClothesShop);
            menuMap.Add("bed", uiBed);
            menuMap.Add("minigames",uiMinigames);
            // Example: menuMap.Add("bathroom", uiBathroom);
        }
        private void OnEnable()
        {
            PlayerSave.OnExpChanged += RefreshEXP;           
        }

        private void OnDisable()
        {
            PlayerSave.OnExpChanged -= RefreshEXP;
            LanguageManager.LanguageManager.onLanguageChanged -= UpdateSceneName;
        }

        private void Start()
        {
            bool isNew = string.IsNullOrEmpty(PlayerSave.GetNickname());
            uiNewPlayer.SetActive(isNew);
            uiGame.SetActive(!isNew);
            LanguageManager.LanguageManager.onLanguageChanged += UpdateSceneName;
            if (isNew)
            {
                startMenu.SetActive(true);
                selectMenu.SetActive(false);
            }
            else LoadAccountData();           
          
        }

        #endregion

        #region Public API ------------------------------------------------------

        /// <summary>
        /// Opens an in‑game menu by id (e.g. “fridge”, “shop”).<br/>
        /// Closes all other menus first.<br/>
        /// Ignores the call if a scenario transition is running.
        /// </summary>
        public void OpenMenu(string menuId)
        {
            if (sceneTweenRunning) return; // avoid mismatched context

            if (!menuMap.TryGetValue(menuId.ToLowerInvariant(), out GameObject panel))
            {
                Debug.LogWarning($"[UIMainMenu] Menu id '{menuId}' not registered.");
                return;
            }
            if (panel.activeInHierarchy)
            {
                panel.SetActive(false);
                return;
            }

            CloseAllMenus();
         
            panel.SetActive(true);
        }

        /// <summary>Closes every registered in‑game menu.</summary>
        public void CloseAllMenus()
        {
            foreach (var kv in menuMap) kv.Value.SetActive(false);
        }

        public PetModel GetPetModel()
        {
            return petModel;
        }
        /// <summary>
        /// Clears all player data and resets the game to the new-player flow.
        /// </summary>
        public void DeleteAccount()
        {
            // Reset all saved data
            PlayerSave.ResetAccount();
            // Reset nickname and selected pet ID (for safety)
            nicknameInput.text = string.Empty;
            selectedPetId = -1;
            // Reset UI states
            uiNewPlayer.SetActive(true);
            uiGame.SetActive(false);
            startMenu.SetActive(true);
            selectMenu.SetActive(false);
            confirmBtn.interactable = false;
            // Clear pet selection entries (if already spawned)
            foreach (var entry in spawnedEntries)
                Destroy(entry.gameObject);
            spawnedEntries.Clear();
            // Clear the pet model
            if (petModel != null)
            {
                Destroy(petModel.gameObject);
                petModel = null;
            }
        }


        #endregion

        #region New‑Player Flow -------------------------------------------------

        private void OnStartGamePressed()
        {
            if (spawnedEntries.Count == 0) SpawnPetEntries();
            AnimateTransition(startMenu, selectMenu, 0.35f);
        }

        private void SpawnPetEntries()
        {
            if (!GameInstance.Instance) return;
            foreach (var pet in GameInstance.Instance.petData)
            {
                var entry = Instantiate(petEntryPrefab, petEntryContainer);
                string language = LanguageManager.LanguageManager.Instance.GetCurrentLanguage();
                string translatedName = GameInstance.Instance.GetTranslatedString(pet.petName, "pet_name", language);
                entry.Initialize(pet, translatedName, OnPetSelected);
                spawnedEntries.Add(entry);
            }
        }

        private void OnPetSelected(PetEntry entry)
        {
            foreach (var e in spawnedEntries) e.SetSelected(e == entry);
            selectedPetId = entry.PetInfo.petId;
            ValidateConfirmButton();
        }

        public void OnNicknameChanged(string _) => ValidateConfirmButton();

        private void ValidateConfirmButton()
        {
            string nick = nicknameInput.text;
            confirmBtn.interactable = nick.Length is >= 3 and <= 20 && selectedPetId >= 0;
        }

        private void OnConfirmPressed()
        {
            PetData _petData = GameInstance.Instance.GetPetDataById(selectedPetId);
            PlayerSave.SetNickname(nicknameInput.text);
            PlayerSave.SetPet(selectedPetId);
            PlayerSave.SetLevel(1);
            PlayerSave.SetCurrentExp(0);
            PlayerSave.SetStat("Health", 50, _petData.petStats.Health);
            PlayerSave.SetStat("Energy", 50, _petData.petStats.Energy);
            PlayerSave.SetStat("Hunger", 50, _petData.petStats.Hunger);
            PlayerSave.SetStat("Hygiene", 50, _petData.petStats.Hygiene);
            PlayerSave.SetStat("Humor", 100, _petData.petStats.Humor);
            PlayerSave.SetStat("BodyFat", 0, _petData.petStats.BodyFat);
            int freeFoodAmount = 25;
            var itemsToAdd = new Dictionary<string, int> { { GameInstance.Instance.foodData[0].foodId.ToString(), freeFoodAmount } };
            PlayerSave.AddItems(itemsToAdd);
            PlayerSave.SetSelectedFood(GameInstance.Instance.foodData[0].foodId.ToString());
            if(GameInstance.Instance.currencyData != null)
            {
                foreach (CurrencyData currency in GameInstance.Instance.currencyData)
                {
                    PlayerSave.AddCoin(currency.coinID, currency.initialAmount);
                }
            }           
            uiNewPlayer.SetActive(false);
            uiGame.SetActive(true);
            LoadAccountData();
        }

        #endregion

        #region Save / Load -----------------------------------------------------

        private void LoadAccountData()
        {
            selectedPetId = PlayerSave.GetPet();

            petNickname.text = PlayerSave.GetNickname();

            int currentLevel = PlayerSave.GetLevel();
            int currentExp = PlayerSave.GetCurrentExp();
            int expNeeded = GameInstance.Instance.expPerLevel.Length >= currentLevel
                ? GameInstance.Instance.expPerLevel[currentLevel - 1]
                : 100;

            float targetFill = expNeeded > 0 ? Mathf.Clamp01((float)currentExp / expNeeded) : 0f;

            level.text = currentLevel.ToString();
            LeanTween.value(levelProgress.gameObject, levelProgress.fillAmount, targetFill, fillTweenDuration)
                .setOnUpdate((float val) => levelProgress.fillAmount = val);

            CloseAllMenus(); 
            InstantLoadScene(0);
            PetData _petData = GameInstance.Instance.GetPetDataById(selectedPetId);
            petModel = Instantiate(_petData.petModel, petModelContainer);
            ToolsManager.Instance.ResetSession();
        }

        public void RefreshEXP()
        {
            int currentLevel = PlayerSave.GetLevel();
            int currentExp = PlayerSave.GetCurrentExp();
            int expNeeded = GameInstance.Instance.expPerLevel.Length >= currentLevel
                ? GameInstance.Instance.expPerLevel[currentLevel - 1]
                : 100;

            float targetFill = expNeeded > 0 ? Mathf.Clamp01((float)currentExp / expNeeded) : 0f;

            level.text = currentLevel.ToString();
            LeanTween.value(levelProgress.gameObject, levelProgress.fillAmount, targetFill, fillTweenDuration)
                .setOnUpdate((float val) => levelProgress.fillAmount = val);
        }

        #endregion

        #region Scenario Navigation -------------------------------------------

        private void ChangeScene(int delta)
        {
            ResetMoodExpression();
            if (sceneTweenRunning) return;
            int target = currentSceneId + delta;
            if (scenes.Exists(s => s.sceneId == target))
                StartCoroutine(SceneTransitionRoutine(target, delta));
        }
        /// <summary>
        /// Resets the pet's expression back to its current mood.
        /// </summary>
        private void ResetMoodExpression()
        {
            if (!petModel || !GameInstance.Instance) return;

            string mood = GameInstance.Instance.GetCurrentPetMood();
            if (!string.IsNullOrEmpty(mood))
                petModel.SetExpressions(mood);
            else
                petModel.SetExpressions();
        }

        private void UpdateSceneName()
        {
            int id = currentSceneId;
            string language = LanguageManager.LanguageManager.Instance.GetCurrentLanguage();
            sceneNameLabel.text = scenes.Find(s => s.sceneId == id).sceneName;
            sceneNameLabel.gameObject.SetActive(false);
            sceneNameLabel.gameObject.SetActive(true);
        }

        private void InstantLoadScene(int id)
        {
            string language = LanguageManager.LanguageManager.Instance.GetCurrentLanguage();
            sceneNameLabel.text = scenes.Find(s => s.sceneId == id).sceneName;
            sceneNameLabel.gameObject.SetActive(false);
            sceneNameLabel.gameObject.SetActive(true);
            SceneTransitionInstantiate(id, out currentBg, out currentOpt);
            SnapRect(currentBg);
            SnapRect(currentOpt);

            PurgeContainer(sceneBgContainer, currentBg);
            PurgeContainer(sceneOptionContainer, currentOpt);

            currentSceneId = id;
            UpdateNavButtons();
        }


        private IEnumerator SceneTransitionRoutine(int id, int direction)
        {
            sceneTweenRunning = true;
            ToggleNavButtons(false);
            CloseAllMenus(); // close any open menu before moving

            string language = LanguageManager.LanguageManager.Instance.GetCurrentLanguage();
            sceneNameLabel.text = scenes.Find(s => s.sceneId == id).sceneName;
            sceneNameLabel.gameObject.SetActive(false);
            sceneNameLabel.gameObject.SetActive(true);
            /* 1 – instantiate new prefabs */
            SceneTransitionInstantiate(id, out GameObject newBg, out GameObject newOpt);

            float width = GetCanvasWidth();
            if (newBg) newBg.GetComponent<RectTransform>().anchoredPosition = new Vector2(direction * width, 0f);
            if (newOpt) newOpt.GetComponent<RectTransform>().anchoredPosition = new Vector2(direction * width, 0f);
            
            yield return null; // 2 – wait one frame

            /* 3 – tweens */
            if (currentBg)
                LeanTween.moveX(currentBg.GetComponent<RectTransform>(),
                                -direction * width, SceneTweenDur).setEaseInCubic()
                         .setOnComplete(() => Destroy(currentBg));

            if (currentOpt)
                LeanTween.moveX(currentOpt.GetComponent<RectTransform>(),
                                -direction * width, SceneTweenDur).setEaseInCubic()
                         .setOnComplete(() => Destroy(currentOpt));

            if (newBg)
                LeanTween.moveX(newBg.GetComponent<RectTransform>(),
                                0f, SceneTweenDur).setEaseOutCubic();

            if (newOpt)
                LeanTween.moveX(newOpt.GetComponent<RectTransform>(),
                                0f, SceneTweenDur).setEaseOutCubic();

            yield return new WaitForSeconds(SceneTweenDur + 0.05f); // 4 – finish

            currentBg = newBg;
            currentOpt = newOpt;
            currentSceneId = id;
            

            PurgeContainer(sceneBgContainer, currentBg);
            PurgeContainer(sceneOptionContainer, currentOpt);
            UpdateNavButtons();

            ToggleNavButtons(true);
            sceneTweenRunning = false;
        }

        /* ---------- helpers ---------- */

        private void SceneTransitionInstantiate(int id, out GameObject bg, out GameObject opt)
        {
            
            ToolsManager.Instance.ResetSession();
           
            GameScene data = scenes.Find(s => s.sceneId == id);
            bg = data.sceneBackgroundObj ? Instantiate(data.sceneBackgroundObj, sceneBgContainer) : null;
            opt = data.sceneOptions ? Instantiate(data.sceneOptions, sceneOptionContainer) : null;
        }

        private void PurgeContainer(Transform container, GameObject keep)
        {
            for (int i = container.childCount - 1; i >= 0; i--)
            {
                Transform child = container.GetChild(i);
                if (child.gameObject != keep) Destroy(child.gameObject);
            }
        }

        private float GetCanvasWidth()
        {
            Canvas c = GetComponentInParent<Canvas>();
            return c ? c.GetComponent<RectTransform>().rect.width : Screen.width;
        }
        private void SnapRect(GameObject go)
        {
            if (!go) return;
            var rt = go.GetComponent<RectTransform>();
            if (rt) rt.anchoredPosition = Vector2.zero;
        }
        private void UpdateNavButtons()
        {
            prevSceneBtn.gameObject.SetActive(scenes.Exists(s => s.sceneId == currentSceneId - 1));
            nextSceneBtn.gameObject.SetActive(scenes.Exists(s => s.sceneId == currentSceneId + 1));
        }

        private void ToggleNavButtons(bool state)
        {
            nextSceneBtn.interactable = state;
            prevSceneBtn.interactable = state;
        }

        #endregion

        #region Generic Panel Transition ---------------------------------------

        /// <summary>
        /// Slides <paramref name="from"/> out to the left and
        /// <paramref name="to"/> in from the right.
        /// </summary>
        public void AnimateTransition(GameObject from, GameObject to, float dur = 0.3f)
        {
            RectTransform rtFrom = from.GetComponent<RectTransform>();
            RectTransform rtTo = to.GetComponent<RectTransform>();
            float width = GetCanvasWidth();

            to.SetActive(true);
            rtTo.anchoredPosition = new Vector2(width, 0f);

            LeanTween.moveX(rtFrom, -width, dur).setEaseOutCubic()
                     .setOnComplete(() => from.SetActive(false));

            LeanTween.moveX(rtTo, 0f, dur).setEaseOutCubic();
        }

        #endregion

        #region Public Buttons --------------------------------------------------
        /// <summary>
        /// Loads the given minigame scene through <see cref="LoadingManager"/>.
        /// Called by <see cref="UIMinigames"/> entries.
        /// </summary>
        public void StartMinigame(MinigameData data)
        {
            if (sceneTweenRunning) return;
            CloseAllMenus();
            LoadingManager.Singleton.StartLoadSceneWithLoadingScreen(data.sceneBuildName);
        }
        #endregion
    }

    /* --------------------------------------------------------------------- */
    [Serializable]
    public struct GameScene
    {
        public int sceneId;
        public NameTranslatedByLanguage[] sceneNameO;
        public string sceneName;
        public GameObject sceneBackgroundObj;
        public GameObject sceneOptions;
    }
}
