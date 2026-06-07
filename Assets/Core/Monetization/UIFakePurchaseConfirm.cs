using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace PetCareGame.Monetization
{
    public class UIFakePurchaseConfirm : MonoBehaviour
    {
        public static UIFakePurchaseConfirm Instance;

        [Header("UI Elements")]
        public GameObject panel;
        public TextMeshProUGUI titleText;
        public Image productIcon;
        public Button confirmButton;
        public Button cancelButton;

        private System.Action onConfirm;
        private System.Action onCancel;

        private void Awake()
        {
            Instance = this;
            panel.SetActive(false);
            confirmButton.onClick.AddListener(OnConfirmButton);
            cancelButton.onClick.AddListener(OnCancelButton);
        }

        public static void Show(string productName, Sprite icon, System.Action confirmCallback, System.Action cancelCallback)
        {
            if (Instance == null)
            {
                Debug.LogError("[IAP-Fake] UIFakePurchaseConfirm instance not found!");
                return;
            }

            Instance.panel.SetActive(true);
            Instance.titleText.text = $"Buy {productName}?";
            Instance.productIcon.sprite = icon;
            Instance.onConfirm = confirmCallback;
            Instance.onCancel = cancelCallback;
        }

        public void OnConfirmButton()
        {
            panel.SetActive(false);
            onConfirm?.Invoke();
        }

        public void OnCancelButton()
        {
            panel.SetActive(false);
            onCancel?.Invoke();
        }
    }
}
