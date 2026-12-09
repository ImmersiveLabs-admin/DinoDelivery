using UnityEngine;
using TMPro;

public class OffscreenPackageIndicator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private TMP_Text arrowText;
    [SerializeField] private TMP_Text distanceText;
    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private Transform playerTransform;

    [Header("Position")]
    [SerializeField] private float screenPadding = 65f;
    [SerializeField] private float distanceOffset = 48f;

    [Header("Bouncy Animation")]
    [SerializeField] private float pulseSpeed = 5f;
    [SerializeField] private float pulseAmount = 0.06f;
    [SerializeField] private float entranceDuration = 0.4f;

    private Transform target;

    private Vector3 originalArrowScale;
    private float appearanceStartTime;

    private void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        if (arrowText != null)
        {
            originalArrowScale =
                arrowText.rectTransform.localScale;

            arrowText.gameObject.SetActive(false);
        }
    }

    public void SetTarget(Transform newTarget)
    {
        if (target == newTarget) return;

        target = newTarget;
        appearanceStartTime = Time.unscaledTime;
    }

    public void ClearTarget()
    {
        target = null;

        if (arrowText != null)
            arrowText.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (target == null || targetCamera == null ||
            arrowText == null || canvasRect == null)
        {
            HideIndicator();
            return;
        }

        Vector3 screenPosition =
            targetCamera.WorldToScreenPoint(target.position);

        bool isVisible =
            screenPosition.z > 0 &&
            screenPosition.x >= 0 &&
            screenPosition.x <= Screen.width &&
            screenPosition.y >= 0 &&
            screenPosition.y <= Screen.height;

        if (isVisible)
        {
            HideIndicator();
            return;
        }

        arrowText.gameObject.SetActive(true);

        UpdateDistance();
        UpdateArrowPosition(screenPosition);
        UpdateArrowAnimation();
    }

    private void UpdateDistance()
    {
        if (distanceText == null || playerTransform == null)
            return;

        float distance = Vector3.Distance(
            playerTransform.position,
            target.position
        );

        distanceText.text =
            Mathf.RoundToInt(distance) + " m";
    }

    private void UpdateArrowPosition(Vector3 screenPosition)
    {
        Vector2 screenDirection = new Vector2(
            screenPosition.x - Screen.width * 0.5f,
            screenPosition.y - Screen.height * 0.5f
        );

        if (screenPosition.z < 0)
            screenDirection = -screenDirection;

        Vector2 centerLocal;
        Vector2 directionLocal;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            new Vector2(Screen.width * 0.5f, Screen.height * 0.5f),
            null,
            out centerLocal
        );

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            new Vector2(
                Screen.width * 0.5f + screenDirection.x,
                Screen.height * 0.5f + screenDirection.y
            ),
            null,
            out directionLocal
        );

        Vector2 direction = directionLocal - centerLocal;

        if (direction.sqrMagnitude < 0.001f)
            direction = Vector2.up;

        direction.Normalize();

        float halfWidth =
            canvasRect.rect.width * 0.5f - screenPadding;

        float halfHeight =
            canvasRect.rect.height * 0.5f - screenPadding;

        float scaleX = Mathf.Abs(direction.x) > 0.001f
            ? halfWidth / Mathf.Abs(direction.x)
            : float.MaxValue;

        float scaleY = Mathf.Abs(direction.y) > 0.001f
            ? halfHeight / Mathf.Abs(direction.y)
            : float.MaxValue;

        float edgeDistance = Mathf.Min(scaleX, scaleY);

        Vector2 localPosition =
            centerLocal + direction * edgeDistance;

        RectTransform arrowRect = arrowText.rectTransform;

        arrowRect.localPosition = localPosition;

        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg - 90f;

        arrowRect.localRotation =
            Quaternion.Euler(0f, 0f, angle);

        // Mantener el texto de distancia horizontal.
        // También lo colocamos debajo de la flecha
        // independientemente de hacia dónde apunte.
        if (distanceText != null)
        {
            RectTransform distanceRect =
                distanceText.rectTransform;

            distanceRect.localPosition =
                Quaternion.Inverse(arrowRect.localRotation) *
                Vector3.down * distanceOffset;

            distanceRect.localRotation =
                Quaternion.Inverse(arrowRect.localRotation);
        }
    }

    private void UpdateArrowAnimation()
    {
        RectTransform rect = arrowText.rectTransform;

        float pulse = 1f +
            Mathf.Sin(Time.unscaledTime * pulseSpeed) *
            pulseAmount;

        float entrance = 1f;

        float elapsed =
            Time.unscaledTime - appearanceStartTime;

        if (elapsed < entranceDuration)
        {
            float t = Mathf.Clamp01(
                elapsed / entranceDuration
            );

            // Efecto de entrada con rebote.
            float c1 = 1.70158f;
            float c3 = c1 + 1f;

            entrance = 1f +
                c3 * Mathf.Pow(t - 1f, 3f) +
                c1 * Mathf.Pow(t - 1f, 2f);
        }

        rect.localScale =
            originalArrowScale * pulse * entrance;
    }

    private void HideIndicator()
    {
        if (arrowText != null)
            arrowText.gameObject.SetActive(false);
    }
}
