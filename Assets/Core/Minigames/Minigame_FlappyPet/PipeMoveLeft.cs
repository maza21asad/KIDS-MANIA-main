using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Moves a pipe object to the left and destroys it once off-screen.
    /// </summary>
    public class PipeMoveLeft : MonoBehaviour
    {
        [Tooltip("Horizontal speed of the pipe movement.")]
        public float speed = 2f;

        [Tooltip("X-position threshold to destroy the pipe.")]
        public float destroyThresholdX = -15f;

        private void Update()
        {
            if (MiniGameFlappy.Instance.started)
            {
                transform.position += Vector3.left * speed * Time.deltaTime;
            }
           
            if (transform.position.x < destroyThresholdX)
                Destroy(gameObject);
        }
    }
}
