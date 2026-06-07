using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Randomly activates GameObjects from a list using individual delays.
    /// All objects receive their delay at the same time when this script is enabled.
    /// </summary>
    public class RandomActivator : MonoBehaviour
    {
        [Header("Objects to Activate")]
        [Tooltip("List of GameObjects to activate after a random delay.")]
        public List<GameObject> objectsToActivate = new List<GameObject>();

        [Header("Delay Settings")]
        [Tooltip("Minimum time (in seconds) before activating an object.")]
        public float minDelay = 0.5f;

        [Tooltip("Maximum time (in seconds) before activating an object.")]
        public float maxDelay = 2f;

        private void OnEnable()
        {
            foreach (GameObject obj in objectsToActivate)
            {
                if (obj != null)
                {
                    float randomTime = Random.Range(minDelay, maxDelay);
                    StartCoroutine(ActivateAfterDelay(obj, randomTime));
                }
            }
        }

        /// <summary>
        /// Coroutine that activates a GameObject after a delay.
        /// </summary>
        /// <param name="target">The GameObject to activate.</param>
        /// <param name="delay">Time in seconds before activation.</param>
        private IEnumerator ActivateAfterDelay(GameObject target, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (target != null)
                target.SetActive(true);
        }
    }
}
