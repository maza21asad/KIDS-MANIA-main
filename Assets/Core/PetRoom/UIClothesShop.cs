using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame
{
    /// <summary>
    /// Singleton UI for buying pet clothes. Filters out owned items and handles unique purchases.
    /// </summary>
    public class UIClothesShop : MonoBehaviour
    {
        public static UIClothesShop Instance { get; private set; }

        #region Inspector -------------------------------------------------------

        [Header("List")]
        [Tooltip("Prefab used to display each clothing item.")]
        public ClothesEntry clothesEntryPrefab;

        [Tooltip("Parent transform to hold instantiated clothing entries.")]
        public Transform clothesEntryContainer;

        [Header("Buy Popup")]
        public GameObject buyPopup;
        public Image itemIcon;
        public TMP_Text itemName;
        public TMP_Text itemDescription;
        public TMP_Text itemPrice;
        public Image currencyIcon;
        public AudioClip buyAudio;
        public Button confirmPurchase;

        [Header("Filters")]
        [Tooltip("Dropdown to filter clothes by Buy Type (Normal or Premium).")]
        public TMP_Dropdown buyTypeDropdown;

        #endregion

        private readonly List<ClothesEntry> pool = new();
        private PetClothesData selectedCloth;
        private string language;

        private clothBuyType currentBuyTypeFilter = clothBuyType.Normal;
        private string currentSlotFilter = string.Empty;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }

            confirmPurchase.onClick.AddListener(ConfirmBuy);

            if (buyTypeDropdown != null)
            {
                buyTypeDropdown.ClearOptions();
                buyTypeDropdown.AddOptions(new List<string> { "Normal", "Premium" });
                buyTypeDropdown.onValueChanged.AddListener(OnBuyTypeFilterChanged);
            }
        }

        private void OnEnable()
        {
            language = LanguageManager.LanguageManager.Instance.GetCurrentLanguage();
            RefreshShop();
        }

        public void SetClothSlotFilter(string slotType)
        {
            currentSlotFilter = slotType;
            RefreshShop();
        }

        private void OnBuyTypeFilterChanged(int index)
        {
            currentBuyTypeFilter = (clothBuyType)index;
            RefreshShop();
        }

        /* ---------- Listing ---------- */

        private void RefreshShop()
        {
            foreach (Transform c in clothesEntryContainer)
                Destroy(c.gameObject);
            pool.Clear();

            if (GameInstance.Instance?.petClothesData == null) return;

            Dictionary<string, int> owned = PlayerSave.GetAllItems();

            foreach (PetClothesData cd in GameInstance.Instance.petClothesData)
            {
                if (owned.ContainsKey(cd.itemId)) continue;
                if (cd.clothBuyType != currentBuyTypeFilter) continue;
                if (!string.IsNullOrEmpty(currentSlotFilter) && cd.clothSlotType != currentSlotFilter) continue;

                var entry = Instantiate(clothesEntryPrefab, clothesEntryContainer);
                string translatedName = GameInstance.Instance.GetTranslatedString(cd.itemName, "item_name", language);
                entry.Setup(cd, translatedName, OpenBuyPopup);
                pool.Add(entry);
            }

            buyPopup.SetActive(false);
        }

        /* ---------- Buy Flow ---------- */

        private void OpenBuyPopup(PetClothesData data)
        {
            selectedCloth = data;
            UpdatePopupUI();
            buyPopup.SetActive(true);
        }

        private void UpdatePopupUI()
        {
            if (!selectedCloth) return;
            itemIcon.sprite = selectedCloth.itemIcon;
            itemName.text = GameInstance.Instance.GetTranslatedString(selectedCloth.itemName, "item_name", language);
            itemDescription.text = GameInstance.Instance.GetTranslatedString(selectedCloth.itemDescription, "item_description", language);
            itemPrice.text = "$" + selectedCloth.itemPrice.ToString();
            currencyIcon.sprite = GameInstance.Instance.GetCurrencyIconById(selectedCloth.currencyId);
        }

        private void ConfirmBuy()
        {
            string currency = selectedCloth.currencyId;
            int price = selectedCloth.itemPrice;

            if (PlayerSave.GetCoin(currency) < price) return;

            AudioManager.Singleton.PlayAudio(buyAudio);

            PlayerSave.RemoveCoin(currency, price);
            PlayerSave.AddItems(new Dictionary<string, int> { { selectedCloth.itemId, 1 } });
            buyPopup.SetActive(false);

            RefreshShop();
        }
    }
}
