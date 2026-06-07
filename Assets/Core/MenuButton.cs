using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame
{
    /// <summary>
    /// Attach this to any UI Button inside a scenario option prefab.<br/>
    /// Set <see cref="menuId"/> in the Inspector (e.g. “fridge”, “shop”).<br/>
    /// When clicked, it asks <see cref="UIMainMenu"/> to open that menu,
    /// but only if no scenario transition is in progress.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class MenuButton : MonoBehaviour
    {
        [Tooltip("Identifier of the menu to open (must match UIMainMenu map).")]
        public string menuId = "fridge";

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(OnPressed);
        }

        private void OnPressed()
        {
            if (UIMainMenu.Instance)
                UIMainMenu.Instance.OpenMenu(menuId);
        }
    }
}
