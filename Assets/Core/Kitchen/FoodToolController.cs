using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame
{
    /// <summary>
    /// Drag-and-drop food icon that lets the player feed the pet.
    /// PC & Mobile use the built-in ScreenPoint API; WebGL maps the
    /// browser cursor into the 9:16 UI canvas for correct positioning.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class FoodToolController : MonoBehaviour
    {
        #region Setup

        [Header("Visual")]
        [Tooltip("Image component that shows the food icon.")]
        public Image iconImage;

        [Header("Expressions")]
        [Tooltip("Expression ID to trigger while entering pet area.")]
        public string expressionReceive = "receive_food";

        [Tooltip("Expression ID to trigger when food is eaten.")]
        public string expressionEat = "eat_food";

        [Header("Audio")]
        [Tooltip("Audio clip played when food enters pet area.")]
        public AudioClip eatClip;

        [Tooltip("Audio clip played when food is rejected.")]
        public AudioClip rejectFoodClip;

        #endregion

        #region Runtime Fields

        private FoodData food;
        private RectTransform rt;
        private RectTransform container;
        private Camera uiCam;
        private PetTouchHandler handler;
        private PetModel petModel;
        private bool wasOverPet = false;

        #endregion

        /// <summary>
        /// Initializes the tool with the given FoodData.
        /// </summary>
        public void Init(FoodData data)
        {
            food = data;
            if (iconImage)
                iconImage.sprite = food.foodIcon;

            rt = GetComponent<RectTransform>();
            container = ToolsManager.Instance.toolContainer;
            uiCam = container.GetComponentInParent<Canvas>().worldCamera;

            CleaningToolSpawner.CurrentTool = gameObject;

            handler = Object.FindFirstObjectByType<PetTouchHandler>();
            petModel = UIMainMenu.Instance?.GetPetModel();
        }

        /// <summary>
        /// Reads pointer input, moves the icon, handles pet-hover feedback,
        /// and triggers feeding. Applies a 9:16 normalized mapping on WebGL.
        /// </summary>
        private void Update()
        {
#if UNITY_WEBGL
            // WebGL: use mouse input and map to a 9:16 canvas (293×633)
            bool pressed = Input.GetMouseButton(0);
            Vector2 pointer = Input.mousePosition;

            if (!pressed)
            {
                TryFeed();
                Destroy(gameObject);
                return;
            }

            // normalize pointer to [0,1]
            float nx = pointer.x / Screen.width;
            float ny = pointer.y / Screen.height;

            // map into UI container local space
            float w = container.rect.width;
            float h = container.rect.height;
            Vector2 local = new Vector2(
                (nx - 0.5f) * w,
                (ny - 0.5f) * h
            );
            rt.anchoredPosition = local;

            // pet-hover logic
            if (handler && petModel)
            {
                RectTransform petRT = handler.GetComponent<RectTransform>();
                float pw = petRT.rect.width;
                float ph = petRT.rect.height;
                Vector2 petLocal = new Vector2(
                    (nx - 0.5f) * pw,
                    (ny - 0.5f) * ph
                );
                bool inside = Mathf.Abs(petLocal.x) < pw * 0.5f &&
                              Mathf.Abs(petLocal.y) < ph * 0.5f;

                if (inside && !wasOverPet)
                {
                    wasOverPet = true;
                    petModel.SetExpressions(expressionReceive);
                    if (eatClip && AudioManager.Singleton)
                        AudioManager.Singleton.PlayAudio(eatClip);
                }
                else if (!inside && wasOverPet)
                {
                    wasOverPet = false;
                    ResetMoodExpression();
                }
            }
#else
            // PC & Mobile: original logic
#if UNITY_EDITOR || UNITY_STANDALONE
            bool pressed    = Input.GetMouseButton(0);
            Vector2 pointer = Input.mousePosition;
#else
            bool pressed    = Input.touchCount > 0;
            Vector2 pointer = pressed ? Input.GetTouch(0).position : Vector2.zero;
#endif

            if (!pressed)
            {
                TryFeed();
                Destroy(gameObject);
                return;
            }

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    container, pointer, uiCam, out Vector2 local))
            {
                rt.anchoredPosition = local;
            }

            if (handler && petModel)
            {
                RectTransform petRT = handler.GetComponent<RectTransform>();

                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        petRT, pointer, uiCam, out Vector2 localPoint))
                {
                    Vector2 size   = petRT.rect.size;
                    bool inside = Mathf.Abs(localPoint.x) < size.x * 0.5f &&
                                  Mathf.Abs(localPoint.y) < size.y * 0.5f;

                    if (inside && !wasOverPet)
                    {
                        wasOverPet = true;
                        petModel.SetExpressions(expressionReceive);
                        if (eatClip && AudioManager.Singleton)
                            AudioManager.Singleton.PlayAudio(eatClip);
                    }
                    else if (!inside && wasOverPet)
                    {
                        wasOverPet = false;
                        ResetMoodExpression();
                    }
                }
            }
#endif
        }

        /// <summary>
        /// Attempts to feed the pet if the pointer remains over its area.
        /// </summary>
        private void TryFeed()
        {
            if (!handler || !petModel)
            {
                Debug.LogWarning("[FoodTool] Pet handler or model is missing.");
                return;
            }

            RectTransform petRT = handler.GetComponent<RectTransform>();
            bool overPet = RectTransformUtility.RectangleContainsScreenPoint(
                petRT,
                Input.mousePosition,
                uiCam
            );

            if (!overPet)
                return;

            bool accepted = FeedingManager.TryFeed(food);
            if (accepted)
            {
                PetFoodButton.Instance.OnConsumed();
                petModel.SetExpressions(1f, expressionEat);
            }
            else
            {
                if (rejectFoodClip && AudioManager.Singleton)
                    AudioManager.Singleton.PlayAudio(rejectFoodClip);
                petModel.SetExpressions(expressionReceive);
            }
        }

        /// <summary>
        /// Resets the pet's expression back to its current mood.
        /// </summary>
        private void ResetMoodExpression()
        {
            if (!petModel || !GameInstance.Instance) return;

            string mood = GameInstance.Instance.GetCurrentPetMood();
            if (!string.IsNullOrEmpty(mood))
                petModel.SetExpressions(mood);
            else
                petModel.SetExpressions();
        }
    }
}
