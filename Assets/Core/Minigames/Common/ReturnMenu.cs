using PetCareGame;
using UnityEngine;

namespace PetCareGame
{
    public class ReturnMenu : MonoBehaviour
    {
        public string homeSceneName = "Home";
        public void OnReturnHomeClicked()
        {
            LoadingManager.Singleton.StartLoadSceneWithLoadingScreen(homeSceneName);
            Destroy(transform.root.gameObject);
        }
    }
}