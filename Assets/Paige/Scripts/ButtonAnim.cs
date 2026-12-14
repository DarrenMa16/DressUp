
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class ButtonAnim : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    public Image hoverIcon;

    [Header("Animation Settings")]
    public float animationDuration = 0.2f;
    public float slideDistance = 25f;
    public float bounceAmount = 5f;

    private RectTransform iconTransform;
    private Vector2 originalPosition;
    private Coroutine animationRoutine;

    private void Start()
    {
        iconTransform = hoverIcon.GetComponent<RectTransform>();

        originalPosition = iconTransform.anchoredPosition;

        SetAlpha(0f);
        hoverIcon.gameObject.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        PlayAnimation(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        PlayAnimation(false);
    }

    void PlayAnimation(bool show)
    {
        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        animationRoutine = StartCoroutine(AnimateIcon(show));
    }

    IEnumerator AnimateIcon(bool show)
    {
        if (show)
            hoverIcon.gameObject.SetActive(true);

        float elapsed = 0f;

        float startAlpha = hoverIcon.color.a;
        float targetAlpha = show ? 1f : 0f;

        Vector2 startPosition = iconTransform.anchoredPosition;

        Vector2 targetPosition = show
            ? originalPosition
            : originalPosition + Vector2.left * slideDistance;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / animationDuration);

          
            float smoothT = 1f - Mathf.Pow(1f - t, 3f);

            // LERP
            Vector2 position = Vector2.Lerp(
                startPosition,
                targetPosition,
                smoothT
            );

            // Small bounce when appearing
            if (show)
            {
                position.y += Mathf.Sin(t * Mathf.PI) * bounceAmount;
            }

            iconTransform.anchoredPosition = position;

            // Fade animation
            SetAlpha(Mathf.Lerp(startAlpha, targetAlpha, smoothT));

            yield return null;
        }

        iconTransform.anchoredPosition = targetPosition;
        SetAlpha(targetAlpha);

        if (!show)
            hoverIcon.gameObject.SetActive(false);
    }

    void SetAlpha(float alpha)
    {
        Color color = hoverIcon.color;
        color.a = alpha;
        hoverIcon.color = color;
    }
}
