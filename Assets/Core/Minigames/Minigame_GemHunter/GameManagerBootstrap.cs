using UnityEngine;

namespace Match3
{
    /// <summary>
    /// Ensures a GameManager is instantiated manually in scenes where required.
    /// Should be placed in every scene that requires a GameManager.
    /// </summary>
    public class GameManagerBootstrap : MonoBehaviour
    {
        [Tooltip("Reference to the GameManager prefab to instantiate if not present.")]
        public GameManager gameManagerPrefab;

        private void Awake()
        {
            if (GameManager.Instance == null)
            {
                if (gameManagerPrefab == null)
                {
                    Debug.LogError("[GameManagerBootstrap] GameManager prefab not assigned!");
                    return;
                }

                Instantiate(gameManagerPrefab);
                Debug.Log("[GameManagerBootstrap] GameManager instantiated manually.");
            }
        }
    }
}
