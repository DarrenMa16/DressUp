
using UnityEngine;
using TMPro;
using System.Collections;

public class TextAnim : MonoBehaviour
{
    public float duration = 0.8f;
    public float startOffset = 300f;

    private RectTransform rectTransform;
    private Vector2 targetPosition;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        targetPosition = rectTransform.anchoredPosition;

        // Start off-screen to the left
        rectTransform.anchoredPosition =
            targetPosition + new Vector2(-startOffset, 0);

        StartCoroutine(AnimateText());
    }

    IEnumerator AnimateText()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            // Ease-out animation
            float eased = 1f - Mathf.Pow(1f - t, 3f);

            rectTransform.anchoredPosition = Vector2.Lerp(
                targetPosition + new Vector2(-startOffset, 0),
                targetPosition,
                eased
            );

            yield return null;
        }

        rectTransform.anchoredPosition = targetPosition;
    }
}
