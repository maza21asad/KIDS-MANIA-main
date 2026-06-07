using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace PetCareGame
{
    /// <summary>
    /// Toggles tilt control on/off and updates the button icon and label.
    /// </summary>
    public class TiltToggleButton : MonoBehaviour
    {
        [Tooltip("Icon when tilt is ON")]
        public Sprite tiltOnIcon;

        [Tooltip("Icon when tilt is OFF")]
        public Sprite tiltOffIcon;

        [Tooltip("Target button image")]
        public Image buttonImage;

        [Tooltip("Text label showing ON/OFF status")]
        public TextMeshProUGUI statusLabel;

        [Tooltip("Color when tilt is ON")]
        public Color onColor = Color.green;

        [Tooltip("Color when tilt is OFF")]
        public Color offColor = Color.red;

        private JumpPlayerController player;

        private void Start()
        {
            player = FindObjectOfType<JumpPlayerController>();
            UpdateIcon();
        }

        /// <summary>
        /// Toggles the tilt control setting and updates UI elements.
        /// </summary>
        public void ToggleTilt()
        {
            if (player == null)
                return;

            player.useTilt = !player.useTilt;
            UpdateIcon();

            PlayerPrefs.SetInt("TiltControl", player.useTilt ? 1 : 0);
        }

        /// <summary>
        /// Updates the icon and status text based on the current tilt setting.
        /// </summary>
        private void UpdateIcon()
        {
            if (player == null)
                return;

            if (buttonImage != null)
            {
                buttonImage.sprite = player.useTilt ? tiltOnIcon ?? buttonImage.sprite : tiltOffIcon ?? buttonImage.sprite;
            }

            if (statusLabel != null)
            {
                statusLabel.text = player.useTilt ? "ON" : "OFF";
                statusLabel.color = player.useTilt ? onColor : offColor;
            }
        }
    }
}
