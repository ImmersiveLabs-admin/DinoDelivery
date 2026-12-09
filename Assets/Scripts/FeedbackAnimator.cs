
using UnityEngine;
using TMPro;
using System.Collections;

public class FeedbackAnimator : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text feedbackText;

    [Header("Messages")]
    [SerializeField] private string deliveryMessage = "DELIVERED!";
    [SerializeField] private int deliveryPoints = 100;

    [Header("Colors")]
    [SerializeField] private Color deliveryColor = Color.yellow;
    [SerializeField] private Color pointsColor = Color.green;

    [Header("Animation")]
    [SerializeField] private float animationDuration = 0.8f;
    [SerializeField] private float punchScale = 1.5f;
    [SerializeField] private float visibleDuration = 0.35f;

    private Coroutine currentAnimation;

    private Vector3 originalScale;

    private void Awake()
    {
        if (feedbackText == null) return;

        originalScale = feedbackText.rectTransform.localScale;
        feedbackText.gameObject.SetActive(false);
    }

    public void ShowFeedback(string message, Color color)
    {
        if (currentAnimation != null)
            StopCoroutine(currentAnimation);

        currentAnimation = StartCoroutine(
            PlayFeedback(message, color)
        );
    }

    public void ShowDeliveryFeedback(int points)
    {
        if (currentAnimation != null)
            StopCoroutine(currentAnimation);

        currentAnimation = StartCoroutine(
            PlayDeliverySequence(points)
        );
    }

    private IEnumerator PlayDeliverySequence(int points)
    {
        yield return PlaySingleFeedback(
            deliveryMessage,
            deliveryColor
        );

        yield return new WaitForSecondsRealtime(0.12f);

        yield return PlaySingleFeedback(
            "+" + points,
            pointsColor
        );

        currentAnimation = null;
    }

    private IEnumerator PlayFeedback(string message, Color color)
    {
        yield return PlaySingleFeedback(message, color);
        currentAnimation = null;
    }

    private IEnumerator PlaySingleFeedback(
        string message,
        Color color)
    {
        if (feedbackText == null)
            yield break;

        RectTransform rect = feedbackText.rectTransform;

        feedbackText.text = message;
        feedbackText.color = color;
        feedbackText.gameObject.SetActive(true);

        rect.localScale = Vector3.zero;

        float firstPhase = animationDuration * 0.25f;
        float elapsed = 0f;

        // Entrada explosiva
        while (elapsed < firstPhase)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / firstPhase);
            float scale = Mathf.Lerp(0f, punchScale, t);

            rect.localScale = originalScale * scale;

            yield return null;
        }

        // Estabilización
        elapsed = 0f;
        float secondPhase = animationDuration * 0.75f;

        while (elapsed < secondPhase)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / secondPhase);

            float scale = Mathf.Lerp(
                punchScale,
                1f,
                Mathf.SmoothStep(0f, 1f, t)
            );

            rect.localScale = originalScale * scale;

            yield return null;
        }

        rect.localScale = originalScale;

        yield return new WaitForSecondsRealtime(visibleDuration);

        feedbackText.gameObject.SetActive(false);
    }
}
