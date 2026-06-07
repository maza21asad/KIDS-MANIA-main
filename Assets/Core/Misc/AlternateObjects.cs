using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Alternates two GameObjects at a fixed interval to simulate simple animation (e.g. open/close mouth).
    /// </summary>
    public class AlternateObjects : MonoBehaviour
    {
        [Header("Alternating Targets")]
        [Tooltip("First GameObject to alternate (e.g., mouth closed).")]
        public GameObject objectA;

        [Tooltip("Second GameObject to alternate (e.g., mouth open).")]
        public GameObject objectB;

        [Header("Timing")]
        [Tooltip("Time in seconds between each switch.")]
        public float switchInterval = 0.4f;

        private float timer = 0f;
        private bool showA = true;

        private void OnEnable()
        {
            timer = 0f;
            showA = true;
            SetActiveState();
        }

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer >= switchInterval)
            {
                showA = !showA;
                SetActiveState();
                timer = 0f;
            }
        }

        private void SetActiveState()
        {
            if (objectA) objectA.SetActive(showA);
            if (objectB) objectB.SetActive(!showA);
        }

        private void OnDisable()
        {
            // Optionally reset both objects to default state
            if (objectA) objectA.SetActive(true);
            if (objectB) objectB.SetActive(false);
        }
    }
}
