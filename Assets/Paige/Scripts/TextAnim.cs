
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
public class TextAnim : MonoBehaviour
{
    public float duration = 0.8f;
    public float startOffset = 500f;

    private RectTransform rectTransform;
    private Vector2 targetPosition;
    private Vector2 startPosition;

    private Coroutine animationCoroutine;

    private CanvasGroup canvasGroup;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();
    }

    void OnEnable()
    {
        canvasGroup.alpha = 0f;
        StartCoroutine(Init());
    }

    IEnumerator Init()
    {
        //Wait 1 frame
        yield return null;
        canvasGroup.alpha = 1f;

        Canvas.ForceUpdateCanvases();

        targetPosition = rectTransform.anchoredPosition;

        startPosition = targetPosition +
            new Vector2(-startOffset, 0);

        PlayAnimation();
    }

    public void PlayAnimation()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }

        rectTransform.anchoredPosition = startPosition;

        animationCoroutine = StartCoroutine(AnimateText());
    }

    IEnumerator AnimateText()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            float eased = 1f - Mathf.Pow(1f - t, 3f);

            rectTransform.anchoredPosition =
                Vector2.Lerp(startPosition, targetPosition, eased);

            yield return null;
        }

        rectTransform.anchoredPosition = targetPosition;

        animationCoroutine = null;
    }
}
