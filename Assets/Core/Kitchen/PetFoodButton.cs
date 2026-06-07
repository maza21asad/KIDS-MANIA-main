using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PetCareGame
{
    /// <summary>
    /// HUD slot that displays selected food and spawns its tool on pointer down.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class PetFoodButton : MonoBehaviour, IPointerDownHandler
    {
        public static PetFoodButton Instance { get; private set; }

        #region Inspector -------------------------------------------------------
        [Header("UI")]
        public Image icon;
        public TMP_Text amountLabel;
        public GameObject emptyGraphic;

        [Header("Prefab")]
        [Tooltip("Prefab with FoodToolController + Image inside.")]
        public GameObject foodToolPrefab;
        #endregion

        private FoodData loadedFood;

        private void Awake()
        {
            Instance = this;

            GetComponent<Button>().onClick.RemoveAllListeners();
            Clear();

            LoadSelectedFood(); 
        }


        private void LoadSelectedFood()
        {
            string foodIdStr = PlayerSave.GetSelectedFood();
            if (string.IsNullOrEmpty(foodIdStr) || foodIdStr == "-1") return;

            if (!int.TryParse(foodIdStr, out int foodId)) return;

            FoodData data = GameInstance.Instance.GetFoodDataById(foodId);
            if (data == null) return;

            if (PlayerSave.GetItemCount(foodIdStr) > 0)
                SetFood(data);
            else
                PlayerSave.SetSelectedFood("-1");
        }

        public void SetFood(FoodData data)
        {
            loadedFood = data;

            icon.sprite = data.foodIcon;
            int qty = PlayerSave.GetItemCount(data.foodId.ToString());
            amountLabel.text = qty.ToString();

            icon.enabled = amountLabel.enabled = true;
            emptyGraphic.SetActive(false);
        }


        public void OnConsumed()
        {
            if (loadedFood == null) return;

            string id = loadedFood.foodId.ToString();

            PlayerSave.RemoveItems(new Dictionary<string, int> { { id, 1 } });

            int left = PlayerSave.GetItemCount(id);

            if (left <= 0)
            {
                PlayerSave.SetSelectedFood("-1"); 
                Clear();
            }
            else
            {
                amountLabel.text = left.ToString();
            }
        }


        public void Clear()
        {
            loadedFood = null;
            icon.enabled = amountLabel.enabled = false;
            emptyGraphic.SetActive(true);
        }


        public void OnPointerDown(PointerEventData eventData)
        {
            if (!loadedFood || !foodToolPrefab) return;

            CleaningToolSpawner.DisposeTool();

            GameObject toolGO = Instantiate(
                foodToolPrefab,
                ToolsManager.Instance.toolContainer);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                ToolsManager.Instance.toolContainer,
                eventData.position,
                ToolsManager.Instance
                           .toolContainer
                           .GetComponentInParent<Canvas>()
                           .worldCamera,
                out Vector2 localPos);

            var rt = toolGO.GetComponent<RectTransform>();
            rt.anchoredPosition = localPos;

            toolGO.GetComponent<FoodToolController>().Init(loadedFood);
        }
    }
}
