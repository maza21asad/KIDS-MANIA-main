/*
 *  FoodEntry.cs
 *  -------------------------------------------------------------------------
 *  Re‑usable UI element for both Shop and Fridge lists.
 */
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame
{
    public class FoodEntry : MonoBehaviour
    {
        #region Inspector -------------------------------------------------------
        public Image icon;
        public Image currencyIcon;
        public TMP_Text nameLabel;
        public TMP_Text priceOrQtyLabel;
        public Button actionButton;
        #endregion

        public FoodData Data { get; private set; }

        /// <param name="ownedAmount">Quantity owned (for fridge list).</param>
        /// <param name="showPrice">True = shop mode; false = fridge mode.</param>
        public void Setup(FoodData data, int ownedAmount,
                          System.Action<FoodEntry> onPressed, bool showPrice)
        {
            Data = data;
            icon.sprite = data.foodIcon;
            if (currencyIcon != null) currencyIcon.sprite = GameInstance.Instance.GetCurrencyIconById(data.currencyId);
            string currentLang = LanguageManager.LanguageManager.Instance.GetCurrentLanguage();
            nameLabel.text = GameInstance.Instance.GetTranslatedString(data.foodName,"food_name", currentLang);
            priceOrQtyLabel.text = showPrice
                                   ? $"${data.price}"
                                   : $"x{ownedAmount}";

            actionButton.onClick.AddListener(() => onPressed?.Invoke(this));
        }
    }
}
