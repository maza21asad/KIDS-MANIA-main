using UnityEngine;

namespace PetCareGame
{
    [RequireComponent(typeof(Collider2D))]
    public class FoodItemGame : MonoBehaviour
    {
        public enum FoodType { Good, Bad }

        [Header("Food Settings")]
        public FoodType foodType = FoodType.Good;
        public int scoreValue = 1;
        public AudioClip catchSound;
        public AudioClip missSound;

        private bool collected;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            collected = false;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            Debug.Log($"[FoodItemGame] Triggered with: {other.name}, Tag: {other.tag}, FoodType: {foodType}");

            if (other.CompareTag("Player"))
            {
                collected = true;

                if (foodType == FoodType.Good)
                {
                    Debug.Log("[FoodItemGame] Good food collected.");
                    AudioManager.Singleton.PlayAudio(catchSound, "vfx");
                    MinigameFoodFlick.Instance.CollectFood(scoreValue);
                }
                else if (foodType == FoodType.Bad)
                {
                    Debug.Log("[FoodItemGame] Bad food collected (penalty).");
                    AudioManager.Singleton.PlayAudio(missSound, "vfx");
                    MinigameFoodFlick.Instance.MissFood();
                }

                Destroy(gameObject);
            }
            else if (foodType == FoodType.Bad && other.CompareTag("Platform"))
            {
                Debug.Log("[FoodItemGame] Bad food hit platform.");
                AudioManager.Singleton.PlayAudio(missSound, "vfx");
                Destroy(gameObject);
            }
        }

        private void OnBecameInvisible()
        {
            if (!collected && foodType == FoodType.Good)
            {
                Debug.Log("[FoodItemGame] Good food missed (became invisible without collection).");
                MinigameFoodFlick.Instance.MissFood();
            }

            Destroy(gameObject);
        }
    }
}
