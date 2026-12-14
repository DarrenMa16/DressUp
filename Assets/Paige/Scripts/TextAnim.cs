
using UnityEngine;
using System.Collections;

public class TextAnim : MonoBehaviour
{
    public float duration = 0.8f;
    public float startOffset = 500f;

    private RectTransform rectTransform;
    private Vector2 targetPosition;
    private Vector2 startPosition;

    private Coroutine animationCoroutine;

    void OnEnable()
    {
        StartCoroutine(Init());
    }

    IEnumerator Init()
    {
        rectTransform = GetComponent<RectTransform>();

        // Wait for Unity's UI layout to finish
        yield return null;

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
