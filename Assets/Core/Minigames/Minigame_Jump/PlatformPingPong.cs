using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Makes a platform move horizontally in a ping‑pong pattern.
    /// The movement can be defined by world‑space coordinates or by an
    /// offset from the initial position.
    /// </summary>
    [DisallowMultipleComponent]
    public class PlatformPingPong : MonoBehaviour
    {
        #region Inspector -------------------------------------------------------

        [Header("Movement Mode")]
        [Tooltip("If true, uses world‑space XMin/XMax. If false, uses offset.")]
        public bool useWorldSpaceLimits = false;

        [Header("World‑Space Limits")]
        [Tooltip("Absolute world‑space X where the platform turns back (left bound).")]
        public float worldXMin = -5f;

        [Tooltip("Absolute world‑space X where the platform turns back (right bound).")]
        public float worldXMax = 5f;

        [Header("Offset Limits")]
        [Tooltip("Distance to move left from the initial position.")]
        public float offsetLeft = 2f;

        [Tooltip("Distance to move right from the initial position.")]
        public float offsetRight = 2f;

        [Header("Speed")]
        [Tooltip("Movement speed (units per second).")]
        public float moveSpeed = 2f;

        #endregion

        private float xMin;
        private float xMax;
        private int direction = 1; // 1 = right, -1 = left

        private void Start()
        {
            if (useWorldSpaceLimits)
            {
                xMin = worldXMin;
                xMax = worldXMax;
            }
            else
            {
                xMin = transform.position.x - offsetLeft;
                xMax = transform.position.x + offsetRight;
            }
        }

        private void Update()
        {
            Vector3 pos = transform.position;
            pos.x += direction * moveSpeed * Time.deltaTime;
            transform.position = pos;

            // Check bounds and reverse direction
            if (pos.x <= xMin && direction < 0)
                direction = 1;
            else if (pos.x >= xMax && direction > 0)
                direction = -1;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            // Visual aid in the Scene view
            Gizmos.color = Color.yellow;
            float y = Application.isPlaying ? transform.position.y : transform.position.y;
            float z = Application.isPlaying ? transform.position.z : transform.position.z;

            float left = useWorldSpaceLimits ? worldXMin : transform.position.x - offsetLeft;
            float right = useWorldSpaceLimits ? worldXMax : transform.position.x + offsetRight;

            Gizmos.DrawLine(new Vector3(left, y, z), new Vector3(right, y, z));
            Gizmos.DrawSphere(new Vector3(left, y, z), 0.1f);
            Gizmos.DrawSphere(new Vector3(right, y, z), 0.1f);
        }
#endif
    }
}
