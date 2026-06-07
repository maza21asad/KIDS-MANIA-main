using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame
{
    /// <summary>
    /// UI panel for displaying owned pet clothes and allowing selection by slot.
    /// </summary>
    public class UIClothes : MonoBehaviour
    {
        public static UIClothes Instance { get; private set; }

        #region Inspector -------------------------------------------------------

        [Header("Clothes Grid")]
        [Tooltip("Prefab used to display each clothing item.")]
        public ClothesEntry clothesEntryPrefab;

        [Tooltip("Parent transform to hold instantiated clothing entries.")]
        public Transform clothesEntryContainer;

        [Header("Filter Options")]
        [Tooltip("Dropdown to filter clothes by type (Normal/Premium).")]
        public TMP_Dropdown typeDropdown;

        #endregion

        private readonly List<ClothesEntry> pool = new();
        private string slotFilter = "";
        private clothBuyType typeFilter = clothBuyType.Normal;
        private string language;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }

            typeDropdown.onValueChanged.AddListener(i =>
            {
                typeFilter = (clothBuyType)i;
                RefreshClothes();
            });
        }

        private void OnEnable()
        {
            language = LanguageManager.LanguageManager.Instance.GetCurrentLanguage();
            RefreshClothes();
        }

        public void SetClothSlotFilter(string slotType)
        {
            slotFilter = slotType;
            RefreshClothes();
        }

        private void RefreshClothes()
        {
            foreach (Transform c in clothesEntryContainer)
                Destroy(c.gameObject);
            pool.Clear();

            if (GameInstance.Instance?.petClothesData == null) return;

            Dictionary<string, int> owned = PlayerSave.GetAllItems();

            foreach (PetClothesData cd in GameInstance.Instance.petClothesData)
            {
                if (!owned.ContainsKey(cd.itemId)) continue;
                if (!string.IsNullOrEmpty(slotFilter) && cd.clothSlotType != slotFilter) continue;
                if (cd.clothBuyType != typeFilter) continue;
                string selectedItem = PlayerSave.GetSelectedClothes(cd.clothSlotType);
                var entry = Instantiate(clothesEntryPrefab, clothesEntryContainer);
                entry.selected.gameObject.SetActive(selectedItem == cd.itemId);
                string translatedName = GameInstance.Instance.GetTranslatedString(cd.itemName, "item_name", language);
                entry.Setup(cd, translatedName, OnClothSelected);
                pool.Add(entry);
            }
        }

        private void OnClothSelected(PetClothesData data)
        {
            PlayerSave.SetSelectedClothes(data.clothSlotType, data.itemId);
            Debug.Log($"Selected clothing: {data.itemId} for slot {data.clothSlotType}");

            if (data.overridePetColor)
            {
                PlayerSave.SetPetColor(data.overrideColor);
                Debug.Log($"Override pet color set to: {data.overrideColor}");
            }
            RefreshClothes();
            UIMainMenu.Instance.GetPetModel().UpdateColor();
            UIMainMenu.Instance.GetPetModel().ApplyEquippedClothes();
        }

    }
}
