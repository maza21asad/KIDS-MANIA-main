using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame
{
    /// <summary>
    /// UI Profile Panel – allows changing the pet nickname and adjusting audio volumes.
    /// </summary>
    public class UIProfile : MonoBehaviour
    {
        [Header("Nickname Change")]
        [Tooltip("Input field to enter the new nickname.")]
        public TMP_InputField nicknameInput;

        [Tooltip("ID of the currency required to change the nickname.")]
        public string currencyId;

        [Tooltip("Cost in coins to change the nickname.")]
        public int price = 10;

        public Image currencyIcon;

        public TextMeshProUGUI priceText;

        [Tooltip("Button used to confirm the nickname change.")]
        public Button confirmButton;

        [Header("Audio Volume Sliders")]
        [Tooltip("Slider for Master volume.")]
        public Slider masterSlider;

        [Tooltip("Slider for VFX volume.")]
        public Slider vfxSlider;

        [Tooltip("Slider for Ambience volume.")]
        public Slider ambienceSlider;

        private void Start()
        {
            // Setup initial slider values
            if (AudioManager.Singleton != null)
            {
                masterSlider.value = AudioManager.Singleton.masterVolume;
                vfxSlider.value = AudioManager.Singleton.vfxVolume;
                ambienceSlider.value = AudioManager.Singleton.ambienceVolume;
            }

            currencyIcon.sprite = GameInstance.Instance.GetCurrencyIconById(currencyId);
            priceText.text = price.ToString();
            // Hook slider events
            masterSlider.onValueChanged.AddListener(value => SetVolume("master", value));
            vfxSlider.onValueChanged.AddListener(value => SetVolume("vfx", value));
            ambienceSlider.onValueChanged.AddListener(value => SetVolume("ambient", value));

            if (AudioManager.Singleton != null)
            {
                float m = AudioManager.Singleton.masterVolume;
                float v = AudioManager.Singleton.vfxVolume;
                float a = AudioManager.Singleton.ambienceVolume;

                masterSlider.value = m;
                vfxSlider.value = v;
                ambienceSlider.value = a;
            }

            // Hook button
            confirmButton.onClick.AddListener(ChangeNickname);
        }

        /// <summary>
        /// Sets the volume of the specified audio channel.
        /// </summary>
        /// <param name="tag">The audio tag ("master", "vfx", "ambient").</param>
        /// <param name="value">The new volume value (0‑1).</param>
        private void SetVolume(string tag, float value)
        {
            if (AudioManager.Singleton != null)
                AudioManager.Singleton.SetBuiltInVolume(tag, value);
        }

        /// <summary>
        /// Changes the pet nickname if the player has enough currency.
        /// </summary>
        private void ChangeNickname()
        {
            string newNick = nicknameInput.text.Trim();
            if (newNick.Length < 3 || newNick.Length > 20)
            {
                Debug.LogWarning("[UIProfile] Nickname must be between 3 and 20 characters.");
                return;
            }

            int currentCoins = PlayerSave.GetCoin(currencyId);
            if (currentCoins < price)
            {
                Debug.LogWarning("[UIProfile] Not enough coins to change nickname.");
                return;
            }

            PlayerSave.RemoveCoin(currencyId, price);
            PlayerSave.SetNickname(newNick);
            Debug.Log($"[UIProfile] Nickname changed to '{newNick}' for {price} {currencyId}.");
        }
    }
}
