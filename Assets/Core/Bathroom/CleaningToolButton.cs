using UnityEngine;
using UnityEngine.EventSystems;

namespace PetCareGame
{
    /// <summary>
    /// UI button that spawns a cleaning tool on Pointer‑Down and removes it on
    /// Pointer‑Up. Funciona tanto com mouse quanto com touch.
    /// </summary>
    public class CleaningToolButton : MonoBehaviour,
                                      IPointerDownHandler,
                                      IPointerUpHandler,
                                      IPointerExitHandler
    {
        [Tooltip("Prefab with CleaningToolController attached.")]
        public GameObject toolPrefab;

        [Tooltip("The audio clip that plays when the button is clicked.")]
        public AudioClip buttonClickAudio;

        [Tooltip("The tag used for categorizing the audio (Master, VFX, Ambient, Custom).")]
        public string audioTag = "master";

        public void OnPointerDown(PointerEventData _)
        {
            ToolsManager.Instance?.SpawnTool(toolPrefab);
            AudioManager.Singleton.PlayAudio(buttonClickAudio, audioTag);
        }

        public void OnPointerUp(PointerEventData _)
        {
            CleaningToolSpawner.DisposeTool();
        }

        public void OnPointerExit(PointerEventData _)
        {
            if (!Input.GetMouseButton(0) && Input.touchCount == 0)
                CleaningToolSpawner.DisposeTool();
        }
    }
}
