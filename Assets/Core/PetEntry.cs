using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace PetCareGame
{
    /// <summary>
    /// UI entry representing a pet choice in the New‑Player flow.
    /// </summary>
    public class PetEntry : MonoBehaviour
    {
        [Header("UI")]
        public Image icon;
       
        public TMP_Text nameLabel;
        public GameObject selectedOverlay;
        public Button button;

        public PetData PetInfo { get; private set; }

        private System.Action<PetEntry> onSelected;

        /// <summary>Initializes the entry with data and callback.</summary>
        public void Initialize(PetData data,string nameTranslated ,System.Action<PetEntry> onSelect)
        {
            PetInfo = data;
            onSelected = onSelect;
            icon.sprite = data.petIcon;
            icon.rectTransform.localScale = data.scale;
            nameLabel.text = nameTranslated;
            SetSelected(false);

            button.onClick.AddListener(() => onSelected?.Invoke(this));
        }

        public void SetSelected(bool isSelected)
        {
            selectedOverlay.SetActive(isSelected);
        }
    }
}
