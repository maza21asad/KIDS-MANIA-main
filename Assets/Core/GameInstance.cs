using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace PetCareGame
{
    /// <summary>
    /// Holds global ScriptableObjects (e.g., pet catalog) loaded in the main menu.
    /// </summary>
    public class GameInstance : MonoBehaviour
    {

        [Header("Catalogs")]
        [Tooltip("Array of all available pets.")]
        public PetData[] petData;
        [Tooltip("Array of all available minigames.")]
        public CurrencyData[] currencyData;
        [Tooltip("Array of all available foods.")]
        public FoodData[] foodData;
        [Tooltip("Array of all available minigames.")]
        public MinigameData[] minigameData;
        [Tooltip("Array of all available pet clothes.")]
        public PetClothesData[] petClothesData;

        [Header("Game Rules")]
        public PetRules petRules;

        [Header("EXP Settings")]
        public int initialExp;
        public int finalExp;
        public int maxLevel;
        public ExpProgressType expProgressType;
        public int[] expPerLevel;

        public static GameInstance Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }

            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }

        public PetData GetPetDataById(int id)
        {
            foreach (PetData petItem in petData)
            {
                if (petItem.petId == id)
                {
                    return petItem;
                }
            }
            return null;
        }

        public FoodData GetFoodDataById(int id)
        {
            foreach (FoodData foodItem in foodData)
            {
                if (foodItem.foodId == id)
                {
                    return foodItem;
                }
            }
            return null;
        }

        /// <summary>
        /// Returns the current mood ID of the selected pet based on PetRules, using reflection to access max stat values.
        /// </summary>
        public string GetCurrentPetMood()
        {
            if (petRules == null || petRules.moodConditions == null || petRules.moodConditions.Count == 0)
                return string.Empty;

            int petId = PlayerSave.GetPet();
            PetData petData = GetPetDataById(petId);
            if (petData == null)
                return string.Empty;

            string bestMood = string.Empty;
            int bestPriority = int.MinValue;

            foreach (var mood in petRules.moodConditions)
            {
                bool isValid = mood.useAndLogic;

                foreach (var condition in mood.conditions)
                {
                    int currentStat = PlayerSave.GetStat(condition.statId);
                    var statField = typeof(PetStats).GetField(condition.statId);
                    int maxStat = statField != null ? (int)statField.GetValue(petData.petStats) : 100;

                    float percent = maxStat > 0 ? (float)currentStat / maxStat : 0f;

                    bool conditionMet = condition.invert
                        ? percent >= condition.threshold
                        : percent < condition.threshold;

                    if (mood.useAndLogic)
                        isValid &= conditionMet;
                    else
                        isValid |= conditionMet;
                }

                if (isValid && mood.priority > bestPriority)
                {
                    bestPriority = mood.priority;
                    bestMood = mood.moodId;
                }
            }

            return bestMood;
        }

        /// <summary>
        /// Returns the maximum allowed value of a specific stat for a given pet.
        /// If the stat is not found in <see cref="PetStats"/>, returns 100 as fallback.
        /// </summary>
        /// <param name="petId">The ID of the pet to retrieve stats from.</param>
        /// <param name="statId">The name of the stat to retrieve the maximum value for.</param>
        /// <returns>The maximum value of the requested stat.</returns>
        public int GetMaxStatValueById(int petId, string statId)
        {
            PetData petData = GetPetDataById(petId);
            if (petData == null)
                return 100; // Default fallback

            var statField = typeof(PetStats).GetField(statId);
            if (statField == null)
                return 100; // Stat not found, fallback

            return (int)statField.GetValue(petData.petStats);
        }


        public PetModel InstantiatePetModel(Transform container)
        {
            int selectedPetId = PlayerSave.GetPet();
            PetData _petData = GetPetDataById(selectedPetId);
            if (_petData == null || _petData.petModel == null) return null;

            var instance = Instantiate(_petData.petModel, container);
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localScale = Vector3.one;
            instance.transform.localRotation = Quaternion.identity;
            return instance;
        }



        public Sprite GetCurrencyIconById(string _currencyId)
        {
            foreach(CurrencyData currency in currencyData)
            {
                if(currency.coinID == _currencyId) return currency.icon;
            }
            return null;
        }

        public string GetTranslatedString(NameTranslatedByLanguage[] translations, string fallback, string currentLang)
        {
            if (translations != null)
            {
                foreach (var trans in translations)
                {
                    if (!string.IsNullOrEmpty(trans.LanguageId)
                        && trans.LanguageId.Equals(currentLang)
                        && !string.IsNullOrEmpty(trans.Translate))
                    {
                        return trans.Translate;
                    }
                }
            }
            return fallback;
        }

        public string GetTranslatedString(DescriptionTranslatedByLanguage[] translations, string fallback, string currentLang)
        {
            if (translations != null)
            {
                foreach (var trans in translations)
                {
                    if (!string.IsNullOrEmpty(trans.LanguageId)
                        && trans.LanguageId.Equals(currentLang)
                        && !string.IsNullOrEmpty(trans.Translate))
                    {
                        return trans.Translate;
                    }
                }
            }
            return fallback;
        }
    }
    /// <summary>
    /// Contains translation data for a name by language.
    /// </summary>
    [System.Serializable]
    public struct NameTranslatedByLanguage
    {
        public string LanguageId;
        public string Translate;
    }

    /// <summary>
    /// Contains translation data for a description by language.
    /// </summary>
    [System.Serializable]
    public struct DescriptionTranslatedByLanguage
    {
        public string LanguageId;

        [TextArea]
        public string Translate;
    }
    [System.Serializable]
    public enum ExpProgressType
    {
        Linear,
        Exponential
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(GameInstance))]
    public class GameInstanceEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space(10);

            if (GUILayout.Button("🧮 Auto-fill EXP per Level", GUILayout.Height(30)))
            {
                GameInstance instance = (GameInstance)target;
                Undo.RecordObject(instance, "Auto-fill EXP");

                int maxLevels = Mathf.Max(2, instance.maxLevel); 
                instance.expPerLevel = new int[maxLevels];

                float start = instance.initialExp;
                float end = instance.finalExp;

                for (int i = 0; i < maxLevels; i++)
                {
                    float t = i / (float)(maxLevels - 1); 

                    float value = instance.expProgressType == ExpProgressType.Linear
                        ? Mathf.Lerp(start, end, t)
                        : Mathf.Lerp(start, end, t * t); 

                    instance.expPerLevel[i] = Mathf.RoundToInt(value);
                }

                EditorUtility.SetDirty(instance);
                Debug.Log($"EXP auto-fill {maxLevels} levels.");
            }

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("🐾 Mood Debug", EditorStyles.boldLabel);

            if (Application.isPlaying && GameInstance.Instance != null)
            {
                string mood = GameInstance.Instance.GetCurrentPetMood();
                if (!string.IsNullOrEmpty(mood))
                {
                    EditorGUILayout.HelpBox($"Current Pet Mood: {mood}", MessageType.Info);
                }
                else
                {
                    EditorGUILayout.HelpBox("No active mood matched the rules.", MessageType.Warning);
                }
            }
            else
            {
                EditorGUILayout.HelpBox("Enter Play Mode to evaluate pet mood.", MessageType.None);
            }

            

        }

    }
#endif


}

