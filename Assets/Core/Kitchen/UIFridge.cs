using System.Collections.Generic;
using UnityEngine;

namespace PetCareGame
{
    public class UIFridge : MonoBehaviour
    {
        public static UIFridge Instance { get; private set; }

        #region Inspector -------------------------------------------------------
        [Header("List")]
        [Tooltip("Prefab containing a FoodEntry component.")]
        public FoodEntry foodEntryPrefab;

        [Tooltip("Parent transform that will receive instantiated FoodEntry items.")]
        public Transform foodEntryContainer;
        #endregion

  
        private readonly Dictionary<int, FoodData> foodDataById = new();

        #region Unity Lifecycle -------------------------------------------------
        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }

            /* Build one‑time lookup table (foodId → FoodData) */
            if (GameInstance.Instance)
            {
                foreach (FoodData food in GameInstance.Instance.foodData)
                    foodDataById[food.foodId] = food;
            }
        }

        private void OnEnable() => RefreshFridge();
        #endregion

        private void RefreshFridge()
        {
            foreach (Transform child in foodEntryContainer)
                Destroy(child.gameObject);

            Dictionary<string, int> ownedItems = PlayerSave.GetAllItems();
            foreach (var pair in ownedItems)
            {
                string itemIdString = pair.Key;
                int quantity = pair.Value;

                if (!int.TryParse(itemIdString, out int itemId)) continue;

                if (!foodDataById.TryGetValue(itemId, out FoodData food)) continue;

                FoodEntry entry = Instantiate(foodEntryPrefab, foodEntryContainer);
                entry.Setup(food, quantity, OnFoodClicked, showPrice: false);
            }
        }

        /// <summary>
        /// Called by <see cref="FoodEntry"/> when the player taps an item.
        /// Loads the food into the HUD slot and closes the fridge.
        /// </summary>
        private void OnFoodClicked(FoodEntry entry)
        {
            PetFoodButton.Instance.SetFood(entry.Data);  
            PlayerSave.SetSelectedFood(entry.Data.foodId.ToString()); 
            gameObject.SetActive(false);              
        }

    }
}
