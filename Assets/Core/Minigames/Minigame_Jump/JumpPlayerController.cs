using System.Collections;
using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Legacy-Input Jump-Sky controller:
    /// ✓ UI buttons (optional)
    /// ✓ Keyboard (KeyCode)
    /// ✓ Accelerometer tilt
    /// ✓ Automatic jumping + one-way platforms
    /// No New Input System required.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class JumpPlayerController : MonoBehaviour
    {
        #region Inspector --------------------------------------------------

        [Header("Pet Container")]
        public Transform petContainer;

        [Header("Horizontal Movement")]
        [Tooltip("World-units per second at full input.")]
        public float moveSpeed = 6f;

        [Header("Tilt Settings")]
        public bool useTilt = true;

        [Tooltip("Tilt dead-zone (g).")]
        public float tiltDeadZone = 0.02f;

        [Tooltip("Tilt sensitivity after dead-zone.")]
        public float tiltSensitivity = 10f;

        [Tooltip("Low-pass filter 90 % rise time (s).")]
        public float filterTimeConstant = 0.08f;

        [Tooltip("Drift correction (high-pass). 0 = off, 1 = strong.")]
        [Range(0f, 1f)] public float driftCorrection = 0.15f;

        [Header("Keyboard (debug) — KeyCode")]
        public KeyCode leftKeyPrimary = KeyCode.A;
        public KeyCode leftKeyAlt = KeyCode.LeftArrow;
        public KeyCode rightKeyPrimary = KeyCode.D;
        public KeyCode rightKeyAlt = KeyCode.RightArrow;

        [Header("Jump")]
        public float jumpForce = 8f;
        public float jumpDelay = 0.1f;
        public AudioClip jumpClip;

        [Header("Layers")]
        public string playerLayerName = "Player";
        public string platformLayerName = "Platform";

        [Header("Ground Check (optional)")]
        public Transform groundCheck;
        public float groundCheckRadius = 0.12f;

        #endregion

        #region Private ----------------------------------------------------

        Rigidbody2D rb;
        int playerLayer, platformLayer;

        /* Input */
        int uiAxis;       
        float moveAxis;        

        /* Tilt filter */
        bool baselineSet;
        float baselineX;
        float filteredTilt;

        /* State */
        public bool isGrounded, jumpQueued, platformCollisionIgnored;
        float lastJumpSfxTime;
        PetModel petModel; public bool canJumpAnim;

        #endregion

        #region Unity ------------------- ---------------------------

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            playerLayer = LayerMask.NameToLayer(playerLayerName);
            platformLayer = LayerMask.NameToLayer(platformLayerName);
        }

        void Start()
        {
            if (PlayerPrefs.HasKey("TiltControl"))
                useTilt = PlayerPrefs.GetInt("TiltControl") == 1;

            petModel = GameInstance.Instance.InstantiatePetModel(petContainer);
            petModel.StopAllTweens();
            canJumpAnim = petModel.playJumpInMinigame;
        }

        void Update()
        {
            ReadInput();
        }

        void FixedUpdate()
        {
            ApplyHorizontalMovement();
            CheckGrounded();
            HandleOneWayCollision();

            if (!isGrounded && !jumpQueued)
                StartCoroutine(JumpRoutine());
        }

        #endregion

        #region Input ------------------------------------------------------

        void ReadInput()
        {
            /* 1) UI buttons */
            if (uiAxis != 0) { moveAxis = uiAxis; return; }

            /* 2) Keyboard (debug PC) */
            float keyAxis = 0f;
            if (Input.GetKey(leftKeyPrimary) || Input.GetKey(leftKeyAlt)) keyAxis -= 1f;
            if (Input.GetKey(rightKeyPrimary) || Input.GetKey(rightKeyAlt)) keyAxis += 1f;
            if (keyAxis != 0f) { moveAxis = keyAxis; return; }

            /* 3) Tilt (if enabled) */
            if (!useTilt)
            {
                moveAxis = 0f;
                return;
            }

            Vector3 acc = Input.acceleration;

            if (!baselineSet && acc.sqrMagnitude > 0.05f)
            {
                baselineX = acc.x;
                baselineSet = true;
            }

            baselineX = Mathf.Lerp(baselineX, acc.x, driftCorrection * Time.deltaTime);

            float raw = acc.x - baselineX;
            raw = Mathf.Abs(raw) < tiltDeadZone ? 0f : raw * tiltSensitivity;

            float alpha = 1f - Mathf.Exp(-Time.deltaTime / filterTimeConstant);
            filteredTilt = Mathf.Lerp(filteredTilt, raw, alpha);

            moveAxis = Mathf.Abs(filteredTilt) < 0.03f ? 0f : Mathf.Clamp(filteredTilt, -1f, 1f);
        }

        /* UI hooks (optional) */
        public void OnLeftButtonDown() => uiAxis = -1;
        public void OnLeftButtonUp() => uiAxis = 0;
        public void OnRightButtonDown() => uiAxis = 1;
        public void OnRightButtonUp() => uiAxis = 0;

        #endregion

        #region Movement / Physics ----------------------------------------

        void ApplyHorizontalMovement()
        {
            Vector2 v = rb.velocity;
            v.x = moveAxis * moveSpeed;
            rb.velocity = v;
            Debug.Log("Player Jump");
        }

        void HandleOneWayCollision()
        {
            bool descending = rb.velocity.y < -0.01f;

            if (!descending && !platformCollisionIgnored)
            {
                Physics2D.IgnoreLayerCollision(playerLayer, platformLayer, true);
                platformCollisionIgnored = true;
            }
            else if (descending && platformCollisionIgnored)
            {
                Physics2D.IgnoreLayerCollision(playerLayer, platformLayer, false);
                platformCollisionIgnored = false;
            }
        }

        #endregion

        #region Ground / Jump ---------------------------------------------

        void CheckGrounded()
        {
            if (!groundCheck) { isGrounded = false; return; }

            int mask = 1 << platformLayer;
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, mask);
        }

        IEnumerator JumpRoutine()
        {
            jumpQueued = true;
            yield return new WaitForSeconds(jumpDelay);

            if (Time.time - lastJumpSfxTime > 0.5f && jumpClip)
            {
                if (canJumpAnim) petModel.PlayJump();
                Debug.Log("Jump");
                AudioManager.Singleton?.PlayAudio(jumpClip, "vfx");
                lastJumpSfxTime = Time.time;
            }

            if (isGrounded)
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);

            jumpQueued = false;
        }

        #endregion
    }
}
