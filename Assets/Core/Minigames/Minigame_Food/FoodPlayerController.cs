using UnityEngine;

namespace PetCareGame
{
    public class FoodPlayerController : MonoBehaviour
    {
        public float moveSpeed = 8f;
        public float maxXPosition = 4.5f;
        public Transform petContainer;       
        private Vector2 targetPosition;
        [HideInInspector]public PetModel petModel;
        private void Start()
        {
            petModel= GameInstance.Instance.InstantiatePetModel(petContainer);
            petModel.StopAllTweens();
        }

        private void Update()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            float horizontal = Input.GetAxis("Horizontal");
            transform.Translate(horizontal * moveSpeed * Time.deltaTime, 0, 0);
#else
            if (Input.touchCount > 0)
            {
                Vector3 touchPos = Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position);
                targetPosition = new Vector2(Mathf.Clamp(touchPos.x, -maxXPosition, maxXPosition), transform.position.y);
                transform.position = Vector2.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            }
#endif
            ClampPosition();
        }

        private void ClampPosition()
        {
            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, -maxXPosition, maxXPosition);
            transform.position = pos;
        }
    }
}
