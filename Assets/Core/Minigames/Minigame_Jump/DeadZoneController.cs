using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Keeps a trigger collider slightly below the camera.
    /// When the player falls through this area, the minigame ends.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class DeadZoneController : MonoBehaviour
    {
        #region Inspector -------------------------------------------------------

        [Header("Camera")]
        [Tooltip("Reference to the camera that follows the player.")]
        public Camera targetCamera;

        [Header("Offset")]
        [Tooltip("Vertical distance (world units) below the camera centre.")]
        public float verticalOffset = -2f;
        #endregion

        private BoxCollider2D box;

        private void Awake()
        {
            box = GetComponent<BoxCollider2D>();
            box.isTrigger = true;
        }

        private void LateUpdate()
        {
            if (!targetCamera) return;

            Vector3 camPos = targetCamera.transform.position;
            transform.position = new Vector3(camPos.x, camPos.y + verticalOffset, 0f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            // Notify the game manager
            MinigameJump.Instance.Finish(false);
        }
    }
}
