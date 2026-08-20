using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CleanMarket.UI
{
    /// <summary>
    /// Adds a squishy/bouncy micro-animation when hovering or clicking buttons in the UI.
    /// </summary>
    public class SquishyButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [Header("Squishy Animation Settings")]
        [SerializeField] private Vector3 hoverScale = new Vector3(1.06f, 0.94f, 1.0f);
        [SerializeField] private Vector3 pressScale = new Vector3(0.92f, 1.08f, 1.0f);
        [SerializeField] private float animationSpeed = 15f;

        private Vector3 initialScale;
        private Vector3 targetScale;
        private Coroutine animateCoroutine;

        private void Awake()
        {
            initialScale = transform.localScale;
            targetScale = initialScale;
        }

        private void OnEnable()
        {
            transform.localScale = initialScale;
            targetScale = initialScale;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            targetScale = Vector3.Scale(initialScale, hoverScale);
            StartAnimate();
            CleanMarket.Audio.AudioManager.EnsureInstanceExists();
            CleanMarket.Audio.AudioManager.Instance?.PlayButtonHover();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            targetScale = initialScale;
            StartAnimate();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            targetScale = Vector3.Scale(initialScale, pressScale);
            StartAnimate();
            CleanMarket.Audio.AudioManager.EnsureInstanceExists();
            CleanMarket.Audio.AudioManager.Instance?.PlayButtonClick();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            targetScale = Vector3.Scale(initialScale, hoverScale);
            StartAnimate();
        }

        private void StartAnimate()
        {
            if (animateCoroutine != null) StopCoroutine(animateCoroutine);
            animateCoroutine = StartCoroutine(AnimateScale());
        }

        private IEnumerator AnimateScale()
        {
            while (Vector3.Distance(transform.localScale, targetScale) > 0.001f)
            {
                transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * animationSpeed);
                yield return null;
            }
            transform.localScale = targetScale;
        }
    }
}
