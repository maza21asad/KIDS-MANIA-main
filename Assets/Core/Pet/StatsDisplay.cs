using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame
{
    /// <summary>
    /// Displays a stat value on the UI and updates it when the stat changes, including a progress bar.
    /// </summary>
    public class StatsDisplay : MonoBehaviour
    {
        [Header("Stat Settings")]
        [Tooltip("The ID of the stat to display.")]
        public string statId;

        [Tooltip("Text component where the stat value will be displayed.")]
        public TextMeshProUGUI statAmount;

        [Tooltip("Image with Fill type set to Filled, used to show progress.")]
        public Image statFillImage;

        private PetData petData;

        private void OnEnable()
        {
            PlayerSave.OnStatsChanged += UpdateStatDisplay;
            StartCoroutine(WaitForInitializationAndForceUpdate());
        }

        private void OnDisable()
        {
            PlayerSave.OnStatsChanged -= UpdateStatDisplay;
        }

        /// <summary>
        /// Coroutine to delay ForceUpdateStat until GameInstance and petData are available.
        /// </summary>
        private IEnumerator WaitForInitializationAndForceUpdate()
        {
            // Aguarda a GameInstance estar pronta
            while (GameInstance.Instance == null || !GameInstance.Instance)
                yield return null;

            // Aguarda o PetData estar disponível
            int petId = PlayerSave.GetPet();
            while (GameInstance.Instance.GetPetDataById(petId) == null)
                yield return null;

            ForceUpdateStat();
        }

        /// <summary>
        /// Forces the UI to refresh with the current stat value.
        /// </summary>
        public void ForceUpdateStat()
        {
            UpdateStatDisplay(statId, PlayerSave.GetStat(statId));
        }

        /// <summary>
        /// Updates the stat value shown on screen and progress bar when the stat is modified.
        /// </summary>
        /// <param name="changedStatId">The ID of the stat that changed.</param>
        /// <param name="amount">The new value of the stat.</param>
        private void UpdateStatDisplay(string changedStatId, int amount)
        {
            if (changedStatId != statId)
                return;

            int petId = PlayerSave.GetPet();

            petData = GameInstance.Instance.GetPetDataById(petId);
            if (petData == null)
            {
                Debug.LogWarning($"PetData not found for petId {petId}");
                return;
            }

            int maxStat = 0;
            var statField = typeof(PetStats).GetField(changedStatId);
            if (statField != null)
            {
                maxStat = (int)statField.GetValue(petData.petStats);
            }
            else
            {
                Debug.LogWarning($"Stat field '{changedStatId}' not found in PetStats.");
            }

            if (statAmount != null)
                statAmount.text = $"{amount}/{maxStat}";

            if (statFillImage != null && maxStat > 0)
                statFillImage.fillAmount = Mathf.Clamp01((float)amount / maxStat);
        }
    }
}
