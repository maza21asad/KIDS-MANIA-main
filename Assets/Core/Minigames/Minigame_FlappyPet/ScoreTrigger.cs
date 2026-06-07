using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Detects when player passes through the score zone between pipes.
    /// </summary>
    public class ScoreTrigger : MonoBehaviour
    {
        private bool triggered = false;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (triggered) return;
            if (collision.CompareTag("Player"))
            {
                triggered = true;
                MiniGameFlappy.Instance.AddScore(1);
            }
        }
    }
}
