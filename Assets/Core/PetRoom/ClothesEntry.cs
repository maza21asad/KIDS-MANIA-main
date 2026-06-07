using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame
{
    public class ClothesEntry : MonoBehaviour
    {
        [Header("UI Elements")]
        public Image icon;
        public Image selected;
        public TMP_Text nameLabel;
        public TMP_Text priceLabel;
        public Image currencyIcon;
        public Button buyButton;

        private PetClothesData clothData;

        public void Setup(PetClothesData data,string nameTranslated, System.Action<PetClothesData> onPressed)
        {
            clothData = data;
            icon.sprite = data.itemIcon;
            nameLabel.text = nameTranslated;
            if(priceLabel != null) priceLabel.text = data.itemPrice.ToString(); 
            if(currencyIcon != null) currencyIcon.sprite = GameInstance.Instance.GetCurrencyIconById(data.currencyId);
            buyButton.onClick.AddListener(() => onPressed?.Invoke(clothData));
        }
    }
}
