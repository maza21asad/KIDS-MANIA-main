using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// ScriptableObject that represents a minigame available from the home
    /// screen. Stores the icon, localized name and the Unity scene to load.
    /// </summary>
    [CreateAssetMenu(
        fileName = "New Minigame Data",
        menuName = "PetCareGame/Minigame Data")]
    public class MinigameData : ScriptableObject
    {
        [Header("Identification")]
        [Tooltip("Unity scene (Build Settings) to load when the minigame starts.")]
        public string sceneBuildName = "Minigame_Jump";
        [Header("Visuals")]
        [Tooltip("Localized names by language code (e.g. en, pt).")]
        public NameTranslatedByLanguage[] sceneName;

        [Tooltip("Icon shown in the Minigame list.")]
        public Sprite sceneIcon;
        
    }
}
