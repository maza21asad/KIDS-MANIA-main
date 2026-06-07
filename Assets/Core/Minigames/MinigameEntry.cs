using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame
{
    /// <summary>
    /// UI entry for a single minigame in the list.
    /// </summary>
    public class MinigameEntry : MonoBehaviour
    {
        [Header("UI")]
        public Image icon;
        public TextMeshProUGUI title;
        public Button startButton;

        private MinigameData data;
        /// <summary>Populates the entry and wires the click event.</summary>
        public void Setup(MinigameData _data,string _title ,System.Action<MinigameData> onStart)
        {
            data = _data;
            icon.sprite = data.sceneIcon;
            title.text = _title;

            startButton.onClick.RemoveAllListeners();
            startButton.onClick.AddListener(() => onStart?.Invoke(data));
        }
    }
}
