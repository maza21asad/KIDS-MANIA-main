using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Simple camera controller tailored for the “Jump Sky” minigame.
    /// Keeps the player horizontally centred (optional) and
    /// only moves upward – never downward – to emulate the classic
    /// endless‑jumper camera used in games like Pou.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public class CameraControllerJump : MonoBehaviour
    {
        #region Inspector -------------------------------------------------------

        [Header("Target")]
        [Tooltip("Transform of the player the camera should follow.")]
        public Transform target;

        [Header("Horizontal Follow")]
        [Tooltip("Enable horizontal follow. Disable if you prefer a fixed X.")]
        public bool followHorizontal = true;

        [Tooltip("Horizontal offset applied to the target position (0 = centred).")]
        public float horizontalOffset = 0f;

        [Tooltip("Smoothing time (seconds) for horizontal movement.")]
        public float horizontalSmoothTime = 0.1f;

        [Header("Vertical Follow")]
        [Tooltip("Vertical offset applied to the target position.")]
        public float verticalOffset = 2f;

        [Tooltip("Smoothing time (seconds) for vertical movement.")]
        public float verticalSmoothTime = 0.2f;

        [Tooltip("Lowest Y‑coordinate the camera can reach (prevents scrolling down).")]
        public float minY = 0f;

        #endregion

        // Internal damping velocities
        private float velocityX;
        private float velocityY;

        private void LateUpdate()
        {
            if (!target) return;

            Vector3 currentPos = transform.position;

            /* ---------- Horizontal ---------- */
            float desiredX = currentPos.x;
            if (followHorizontal)
                desiredX = target.position.x + horizontalOffset;

            currentPos.x = Mathf.SmoothDamp(
                currentPos.x, desiredX, ref velocityX, horizontalSmoothTime);

            /* ---------- Vertical (only upward) ---------- */
            float desiredY = target.position.y + verticalOffset;
            if (desiredY < currentPos.y)          // Player is below camera → clamp
                desiredY = currentPos.y;
            if (desiredY < minY) desiredY = minY; // Absolute floor

            currentPos.y = Mathf.SmoothDamp(
                currentPos.y, desiredY, ref velocityY, verticalSmoothTime);

            transform.position = currentPos;
        }
    }
}
