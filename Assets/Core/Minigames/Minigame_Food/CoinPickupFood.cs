using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Component for coin prefabs. Awards gold to player when collected.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CoinPickupFood : MonoBehaviour
    {
        [Tooltip("Gold amount awarded when collected.")]
        public int goldAmount = 1;
        public AudioClip goldClip;
        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            MinigameFoodFlick.Instance.AddGold(goldAmount);
            AudioManager.Singleton?.PlayAudio(goldClip,"vfx");
            Destroy(gameObject);
        }

        private void OnBecameInvisible()
        {
            Destroy(gameObject);
        }
    }
}
