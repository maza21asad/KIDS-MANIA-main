using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Singleton panel that lists all available minigames and delegates
    /// launch requests to <see cref="UIMainMenu"/>.
    /// </summary>
    public class UIMinigames : MonoBehaviour
    {
        [Header("List")]
        public MinigameEntry entryPrefab;
        public Transform entryContainer;
        private string language;

        private void OnEnable() 
        {
            RefreshList();
            
        } 

        private void RefreshList()
        {
            foreach (Transform c in entryContainer) Destroy(c.gameObject);

            if (GameInstance.Instance.minigameData == null) return;

            foreach (MinigameData mg in GameInstance.Instance.minigameData)
            {
                language = LanguageManager.LanguageManager.Instance.GetCurrentLanguage();
                string translatedName = GameInstance.Instance.GetTranslatedString(mg.sceneName, "minigame_name", language);
                var entry = Instantiate(entryPrefab, entryContainer);
                entry.Setup(mg, translatedName, UIMainMenu.Instance.StartMinigame);
            }
        }
    }
}
