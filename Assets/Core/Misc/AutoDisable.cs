using System.Collections;
using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Automatically disables the GameObject after a given delay.
    /// </summary>
    public class AutoDisable : MonoBehaviour
    {
        [Header("Auto Disable Settings")]
        [Tooltip("Time in seconds before this GameObject disables itself.")]
        public float disableAfterSeconds = 2f;

        private Coroutine disableCoroutine;

        private void OnEnable()
        {
            // Start auto-disable countdown when enabled
            if (disableCoroutine != null)
                StopCoroutine(disableCoroutine);

            disableCoroutine = StartCoroutine(DisableAfterDelay());
        }

        private void OnDisable()
        {
            // Ensure coroutine stops if the object is manually disabled
            if (disableCoroutine != null)
                StopCoroutine(disableCoroutine);
        }

        /// <summary>
        /// Coroutine to wait and then disable the GameObject.
        /// </summary>
        private IEnumerator DisableAfterDelay()
        {
            yield return new WaitForSeconds(disableAfterSeconds);
            gameObject.SetActive(false);
        }
    }
}
