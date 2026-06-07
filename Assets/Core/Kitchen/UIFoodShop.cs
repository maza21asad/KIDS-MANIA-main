using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame
{
    /// <summary>
    /// Singleton shop UI – lists all available foods and handles purchases.
    /// </summary>
    public class UIFoodShop : MonoBehaviour
    {
        public static UIFoodShop Instance { get; private set; }

        #region Inspector -------------------------------------------------------

        [Header("List")]
        public FoodEntry foodEntryPrefab;
        public Transform foodEntryContainer;

        [Header("Buy Popup")]
        public GameObject buyPopup;
        public Image itemIcon;
        public TMP_Text itemName;
        public TMP_Text itemDescription;
        public TMP_Text itemAmount;
        public TMP_Text itemPrice;
        public Image currencyIcon;
        public AudioClip buyAudio;
        public Button addAmount;
        public Button reduceAmount;
        public Button confirmPurchase;

        #endregion

        private readonly List<FoodEntry> pool = new();
        private FoodData selectedFood;
        private int buyQty = 1;
        private string language;
        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }

            language = LanguageManager.LanguageManager.Instance.GetCurrentLanguage();
            addAmount.onClick.AddListener(() => ChangeQty(+1));
            reduceAmount.onClick.AddListener(() => ChangeQty(-1));
            confirmPurchase.onClick.AddListener(ConfirmBuy);
        }

        private void OnEnable() => RefreshShop();

        /* ---------- Listing ---------- */

        private void RefreshShop()
        {
            foreach (Transform c in foodEntryContainer) Destroy(c.gameObject);
            pool.Clear();

            if (GameInstance.Instance?.foodData == null) return;

            foreach (FoodData fd in GameInstance.Instance.foodData)
            {
                var entry = Instantiate(foodEntryPrefab, foodEntryContainer);
                entry.Setup(fd, 0, e => OpenBuyPopup(e.Data), true);
                pool.Add(entry);
            }
            buyPopup.SetActive(false);
        }

        /* ---------- Buy Flow ---------- */

        private void OpenBuyPopup(FoodData data)
        {
            selectedFood = data;
            buyQty = 1;
            UpdatePopupUI();
            buyPopup.SetActive(true);
        }

        private void ChangeQty(int delta)
        {
            buyQty = Mathf.Clamp(buyQty + delta, 1, 99);
            UpdatePopupUI();
        }

        private void UpdatePopupUI()
        {
            if (!selectedFood) return;
            int currencyAmount = PlayerSave.GetCoin(selectedFood.currencyId);
            itemIcon.sprite = selectedFood.foodIcon;
            itemDescription.text = GameInstance.Instance.GetTranslatedString(selectedFood.foodDescription,"food_desc",language);
            itemName.text = GameInstance.Instance.GetTranslatedString(selectedFood.foodName,"food_name",language);
            itemAmount.text = buyQty.ToString();
            int totalCost = buyQty * selectedFood.price;
            itemPrice.text = totalCost.ToString();
            itemPrice.color = currencyAmount < totalCost ? Color.red : Color.white;
            confirmPurchase.interactable = currencyAmount >= totalCost;
            currencyIcon.sprite = GameInstance.Instance.GetCurrencyIconById(selectedFood.currencyId);
        }

        private void ConfirmBuy()
        {
            int totalCost = buyQty * selectedFood.price;
            if (PlayerSave.GetCoin(selectedFood.currencyId) < totalCost) return;

            PlayerSave.RemoveCoin(selectedFood.currencyId, totalCost);
            AudioManager.Singleton.PlayAudio(buyAudio);
            var itemsToAdd = new Dictionary<string, int> { { selectedFood.foodId.ToString(), buyQty } };
            PlayerSave.AddItems(itemsToAdd);
            buyPopup.SetActive(false);
        }
    }
}
