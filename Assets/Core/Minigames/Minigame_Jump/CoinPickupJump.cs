using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Component for coin prefabs. When the player touches the trigger,
    /// awards gold to the current session and destroys itself.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CoinPickup : MonoBehaviour
    {
        [Tooltip("Gold amount this coin grants.")]
        public int goldAmount = 1;
        public AudioClip goldClip;
        private void Awake()
        {
            // Ensure trigger collider
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            MinigameJump.Instance.AddGold(goldAmount);
            AudioManager.Singleton?.PlayAudio(goldClip);
            Destroy(gameObject);
        }
    }
}
