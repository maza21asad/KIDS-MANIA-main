using System.Collections;
using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Handles pointer-based cleaning tool movement and VFX spawning.
    /// PC & Mobile use built-in ScreenPoint API; WebGL maps browser cursor 
    /// into the 9:16 UI canvas for correct positioning.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class CleaningToolController : MonoBehaviour
    {
        #region Setup

        [Header("Setup")]
        [Tooltip("Type of cleaning tool for progress management.")]
        public CleaningToolType toolType;

        [Tooltip("Looping sound effect for tool usage.")]
        public AudioClip loopSfx;

        [Tooltip("Looping particle prefab (world-space).")]
        public GameObject moveVfxPrefab;

        [Header("Behaviour")]
        [Tooltip("If TRUE, the VFX spawns only while the pointer is over the pet wash zone.")]
        public bool spawnVfxInsideZoneOnly = true;

        [Tooltip("Z-offset from the camera when spawning the VFX.")]
        public float vfxDepthFromCam = 1f;

        #endregion

        #region Runtime Fields

        private RectTransform selfRT;
        private RectTransform containerRT;
        private RectTransform washZoneRT;
        private Transform vfxContainer;
        private Camera uiCam;
        private Camera cam => Camera.main;

        private const float progSpeed = 0.4f;
        private const float moveThreshold = 10f;

        private Vector2 lastLocalPos;
        private GameObject currentMoveVfx;

        private bool pressed;
        private Vector2 screenPos;
        private bool insideZone;

        #endregion

        /// <summary>
        /// Initializes references and starts the looping SFX.
        /// </summary>
        private void Awake()
        {
            selfRT = GetComponent<RectTransform>();
            containerRT = ToolsManager.Instance.toolContainer;
            vfxContainer = ToolsManager.Instance.vfxContainer;
            washZoneRT = ToolsManager.Instance.ActionZone;
            uiCam = containerRT.GetComponentInParent<Canvas>().worldCamera;

            AudioManager.Singleton?.StartLoop(loopSfx, toolType.ToString());
        }

        /// <summary>
        /// Stops the loop SFX and cleans up VFX and tool state.
        /// </summary>
        private void OnDestroy()
        {
            AudioManager.Singleton?.StopLoop(toolType.ToString());
            ToolsManager.Instance?.OnToolDestroyed();
            if (currentMoveVfx) Destroy(currentMoveVfx);
        }

        /// <summary>
        /// Reads pointer input, moves the tool,
        /// updates cleaning progress, and handles destruction.
        /// Applies 9:16 normalized mapping on WebGL.
        /// </summary>
        private void Update()
        {
#if UNITY_WEBGL
            // WebGL: use mouse input and normalize for a 9:16 canvas
            pressed = Input.GetMouseButton(0);
            screenPos = pressed ? Input.mousePosition : Vector2.zero;

            if (!pressed)
            {
                StartCoroutine(DestroyAfterDelay());
                return;
            }

            // normalize pointer to [0,1]
            float nx = screenPos.x / Screen.width;
            float ny = screenPos.y / Screen.height;

            // map into UI container local space
            float w = containerRT.rect.width;
            float h = containerRT.rect.height;
            Vector2 local = new Vector2(
                (nx - 0.5f) * w,
                (ny - 0.5f) * h
            );

            // clamp within container bounds
            Vector2 half = containerRT.rect.size * 0.5f;
            local.x = Mathf.Clamp(local.x, -half.x, half.x);
            local.y = Mathf.Clamp(local.y, -half.y, half.y);

            selfRT.anchoredPosition = local;

            // progress logic
            float moved = Vector2.Distance(local, lastLocalPos);
            lastLocalPos = local;

            insideZone = RectTransformUtility.RectangleContainsScreenPoint(
                washZoneRT, screenPos, null);

            if (insideZone && moved > moveThreshold)
            {
                ToolsManager.Instance.AddProgress(
                    toolType, progSpeed * Time.deltaTime);
            }
#else
            // PC & Mobile: original logic
#if UNITY_EDITOR || UNITY_STANDALONE
            pressed   = Input.GetMouseButton(0);
            screenPos = Input.mousePosition;
#else
            pressed = Input.touchCount > 0;
            screenPos = pressed ? Input.GetTouch(0).position : Vector2.zero;
#endif

            if (!pressed)
            {
                StartCoroutine(DestroyAfterDelay());
                return;
            }

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    containerRT, screenPos, uiCam, out Vector2 localPos))
                return;

            // move tool UI
            Vector2 half = containerRT.rect.size * 0.5f;
            localPos.x = Mathf.Clamp(localPos.x, -half.x, half.x);
            localPos.y = Mathf.Clamp(localPos.y, -half.y, half.y);
            selfRT.anchoredPosition = localPos;

            // progress logic
            float moved = Vector2.Distance(localPos, lastLocalPos);
            lastLocalPos = localPos;

            insideZone = RectTransformUtility.RectangleContainsScreenPoint(
                washZoneRT, screenPos, uiCam);

            if (insideZone && moved > moveThreshold)
            {
                ToolsManager.Instance.AddProgress(
                    toolType, progSpeed * Time.deltaTime);
            }
#endif
        }

        /// <summary>
        /// Spawns or moves the world-space VFX to follow the tool.
        /// </summary>
        private void LateUpdate()
        {
            if (!pressed) return;

            bool allowVfx = !spawnVfxInsideZoneOnly || insideZone;

            if (allowVfx)
            {
                SpawnOrMoveVfx();
            }
            else if (currentMoveVfx)
            {
                Destroy(currentMoveVfx);
                currentMoveVfx = null;
            }
        }

        /// <summary>
        /// Instantiates or moves the VFX prefab in world space.
        /// </summary>
        private void SpawnOrMoveVfx()
        {
            if (!moveVfxPrefab || !vfxContainer) return;

            Vector3 worldPos = cam.ScreenToWorldPoint(
                new Vector3(
                    selfRT.position.x,
                    selfRT.position.y,
                    cam.nearClipPlane + vfxDepthFromCam
                ));

            if (!currentMoveVfx)
            {
                currentMoveVfx = Instantiate(
                    moveVfxPrefab, worldPos, Quaternion.identity, vfxContainer);
            }
            else
            {
                currentMoveVfx.transform.position = worldPos;
            }
        }

        /// <summary>
        /// Destroys the tool one frame after release for smoothness.
        /// </summary>
        private IEnumerator DestroyAfterDelay()
        {
            yield return new WaitForEndOfFrame();
            Destroy(gameObject);
        }
    }
}
