using DentedPixel;
using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame.UI
{
    /// <summary>
    /// Applies UI animations to buttons using LeanTween:
    /// - Pulse: continuously scales the button.
    /// - Shake: randomly shakes the button within a random time interval.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class UIButtonEffects : MonoBehaviour
    {
        #region Inspector -------------------------------------------------------

        [Header("Pulse Animation")]
        [Tooltip("Enable pulsing animation.")]
        public bool enablePulse = true;

        [Tooltip("Scale multiplier for pulse animation.")]
        public float pulseScale = 1.1f;

        [Tooltip("Duration of one pulse cycle (scale up and down).")]
        public float pulseDuration = 1f;

        [Header("Shake Animation")]
        [Tooltip("Enable shake animation.")]
        public bool enableShake = false;

        [Tooltip("Minimum time between shakes (seconds).")]
        public float shakeMinDelay = 3f;

        [Tooltip("Maximum time between shakes (seconds).")]
        public float shakeMaxDelay = 6f;

        [Tooltip("Shake intensity.")]
        public float shakeMagnitude = 10f;

        [Tooltip("Shake duration.")]
        public float shakeDuration = 0.4f;

        #endregion

        #region Private Fields --------------------------------------------------

        private RectTransform rectTransform;
        private Vector3 originalScale;

        #endregion

        #region Unity Methods ---------------------------------------------------

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            originalScale = rectTransform.localScale;
        }

        private void Start()
        {
            if (enablePulse)
                StartPulse();

            if (enableShake)
                StartCoroutine(ShakeLoop());
        }

        #endregion

        #region Pulse Animation -------------------------------------------------

        /// <summary>
        /// Starts a looping pulse animation on the button.
        /// </summary>
        private void StartPulse()
        {
            LeanTween.scale(rectTransform, originalScale * pulseScale, pulseDuration / 2f)
                .setEaseInOutSine()
                .setLoopPingPong();
        }

        #endregion

        #region Shake Animation -------------------------------------------------

        /// <summary>
        /// Coroutine that shakes the button at random intervals continuously.
        /// </summary>
        private System.Collections.IEnumerator ShakeLoop()
        {
            Vector2 originalPos = rectTransform.anchoredPosition;

            while (enableShake)
            {
                float waitTime = Random.Range(shakeMinDelay, shakeMaxDelay);
                yield return new WaitForSeconds(waitTime);

                // Inicia shake
                LeanTween.move(rectTransform, originalPos + Random.insideUnitCircle * shakeMagnitude, shakeDuration)
                    .setEaseShake()
                    .setOnComplete(() =>
                    {
                        rectTransform.anchoredPosition = originalPos;
                    });
            }
        }


        #endregion
    }
}
