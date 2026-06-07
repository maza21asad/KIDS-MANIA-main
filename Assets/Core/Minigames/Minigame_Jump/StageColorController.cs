using System.Collections.Generic;
using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Smoothly blends the camera background color between the current stage
    /// color and the next one. Uses MinigameJump.Instance.stages to avoid
    /// duplicated lists and adds a vertical offset so the first stage color
    /// is already visible when the player starts below its minHeight.
    /// Optimised for mobile (no per‑frame allocations).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public class StageColorController : MonoBehaviour
    {
        #region Inspector -------------------------------------------------------

        [Header("References")]
        [Tooltip("Transform of the player. If left null, resolved at runtime.")]
        public Transform player;

        [Tooltip("Camera whose background color will be changed.")]
        public Camera targetCamera;

        [Header("Behaviour")]
        [Tooltip("Vertical offset applied to player Y before stage evaluation.")]
        public float yOffset = -2f;

        [Tooltip("Time (seconds) for the color to reach 100 % of the target.")]
        public float smoothTime = 0.3f;

        #endregion

        // Cached stage data
        private List<StageDefinitionJump> stages;
        private int currentStageIndex;

        // Runtime color
        private Color currentColor;

        private void Awake()
        {
            if (!targetCamera) targetCamera = GetComponent<Camera>();
            currentColor = targetCamera.backgroundColor;
        }

        private void Start()
        {
            // Resolve references after MinigameJump has executed Awake()
            if (MinigameJump.Instance)
            {
                stages = MinigameJump.Instance.stages;
                if (!player) player = MinigameJump.Instance.player.transform;
            }
        }

        private void Update()
        {
            if (player == null || stages == null || stages.Count == 0) return;

            float y = player.position.y + yOffset;

            /* --------- Stage index (O(1) average) --------- */
            // Move forward
            while (currentStageIndex < stages.Count - 1 &&
                   y >= stages[currentStageIndex].maxHeight)
            {
                currentStageIndex++;
            }
            // Move backward (rare, but covers teleport / designer error)
            while (currentStageIndex > 0 &&
                   y < stages[currentStageIndex].minHeight)
            {
                currentStageIndex--;
            }

            /* --------- Target color --------- */
            Color from = stages[currentStageIndex].stageColor;
            Color to = (currentStageIndex < stages.Count - 1)
                         ? stages[currentStageIndex + 1].stageColor
                         : from;

            float t = 0f;
            if (currentStageIndex < stages.Count - 1)
            {
                float min = stages[currentStageIndex].minHeight;
                float max = stages[currentStageIndex].maxHeight;
                t = Mathf.InverseLerp(min, max, y);
            }

            Color target = Color.Lerp(from, to, t);

            /* --------- Smooth transition --------- */
            float lerpFactor = Time.deltaTime / smoothTime;
            currentColor = Color.Lerp(currentColor, target, lerpFactor);
            targetCamera.backgroundColor = currentColor;
        }
    }
}
