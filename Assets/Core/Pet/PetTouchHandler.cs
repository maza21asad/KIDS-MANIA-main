using UnityEngine;
using UnityEngine.EventSystems;

namespace PetCareGame
{
    /// <summary>
    /// Detects quick tap (hit) vs. drag (affection) on a UI Image.
    /// Animator prefab taken from <see cref="UIMainMenu.Instance"/>.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class PetTouchHandler :
        MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [Header("Thresholds")]
        [Tooltip("Drag distance (pixels) to consider as affection.")]
        public float affectionDragThreshold = 25f;

        [Tooltip("Max time (s) a tap can last to be a hit.")]
        public float tapTimeThreshold = 0.25f;

        private Vector2 startPos;
        private float startTime;
        private bool dragged;
      
        public void OnPointerDown(PointerEventData e)
        {
            if (CleaningToolSpawner.CurrentTool) return; // ignore while holding tool
            startPos = e.position;
            startTime = Time.time;
            dragged = false;
        }

        public void OnDrag(PointerEventData e)
        {
            if (CleaningToolSpawner.CurrentTool) return;
            if (dragged) return;

            dragged = Vector2.Distance(startPos, e.position) > affectionDragThreshold;
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (CleaningToolSpawner.CurrentTool) return;

            if (dragged)
                UIMainMenu.Instance?.GetPetModel().PlayAffection();
            else if (Time.time - startTime <= tapTimeThreshold)
                UIMainMenu.Instance?.GetPetModel().PlayHit();
        }
    }
}
