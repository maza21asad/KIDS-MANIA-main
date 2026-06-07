using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// ScriptableObject that describes a food item available in the game.
    /// </summary>
    [CreateAssetMenu(fileName = "New Food Data", menuName = "PetCareGame/Food Data")]
    public class FoodData : ScriptableObject
    {
        #region Inspector -------------------------------------------------------

        [Header("Identification")]
        [Tooltip("Unique numeric identifier for this food.")]
        public int foodId;

        [Tooltip("Icon shown in UI.")]
        public Sprite foodIcon;

        [Tooltip("Display name.")]
        public NameTranslatedByLanguage[] foodName;

        [Tooltip("Short description for tooltips / pop‑ups.")]
        public DescriptionTranslatedByLanguage[] foodDescription;

        [Tooltip("Purchase price in coins.")]
        public string currencyId = "GO";
        public int price = 1;

        public int expWhenEating = 5;

        [Header("Stats Granted")]
        [Tooltip("Stat changes applied when the pet eats this food.")]
        public PetStats petStats;

        public PetPreference[] preferences;
        #endregion
    }
    [System.Serializable]
    public enum PreferenceLevel { Dislike, Neutral, Like }

    [System.Serializable]
    public struct PetPreference
    {
        public int petId;
        public PreferenceLevel preference;
    }
}
