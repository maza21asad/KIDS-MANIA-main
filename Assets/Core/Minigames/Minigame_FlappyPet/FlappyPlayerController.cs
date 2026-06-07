using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Controls the flying character in the Flappy mini-game with continuous hold-based boosting.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class FlappyPlayerController : MonoBehaviour
    {
        [Header("Settings")]
        [Tooltip("Maximum upward force while holding.")]
        public float maxFlapForce = 5f;

        [Tooltip("Time in seconds to reach max flap force.")]
        public float chargeDuration = 0.4f;

        [Tooltip("Cooldown before allowing a new flap cycle while holding.")]
        public float holdCycleDelay = 0.2f;

        [Header("Audio")]
        public AudioClip flapSound;
        public AudioClip hitSound;

        private Rigidbody2D rb;
        private bool isAlive = true;
        private float holdTimer = 0f;
        private float lastFlapEndTime = 0f;
        private bool isFlapping = false;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
        }

        private void Update()
        {
            if (!isAlive) return;

            if (Input.GetMouseButtonDown(0))
            {
                if (!MiniGameFlappy.Instance.started)
                {
                    MiniGameFlappy.Instance.StartGame();
                    rb.gravityScale = 1f;
                }

                isFlapping = true;
                holdTimer = 0f;
            }

            if (Input.GetMouseButton(0))
            {
                if (isFlapping)
                {
                    holdTimer += Time.deltaTime;
                    float t = Mathf.Clamp01(holdTimer / chargeDuration);
                    float flapForce = Mathf.Lerp(0f, maxFlapForce, t);

                    //rb.linearVelocity = new Vector2(rb.linearVelocity.x, flapForce);

                    if (t >= 1f)
                    {
                        isFlapping = false;
                        lastFlapEndTime = Time.time;
                    }
                }
                else if (Time.time - lastFlapEndTime >= holdCycleDelay)
                {
                    // restart flap cycle
                    isFlapping = true;
                    holdTimer = 0f;
                    AudioManager.Singleton?.PlayAudio(flapSound, "vfx");
                }
            }

            if (Input.GetMouseButtonUp(0))
            {
                isFlapping = false;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!isAlive) return;

            isAlive = false;
            //rb.linearVelocity = Vector2.zero;
            AudioManager.Singleton?.PlayAudio(hitSound, "vfx");
            MiniGameFlappy.Instance.GameOver(false);
        }
    }
}
