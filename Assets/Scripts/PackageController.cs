
using UnityEngine;
using System.Collections;

public class PackageController : MonoBehaviour
{
    [Header("Pickup Effect")]
    [SerializeField] private Transform pickupEffectPoint;
    [SerializeField] private ParticleSystem pickupParticles;

    [Header("Pickup Animation")]
    [SerializeField] private float pickupDuration = 0.35f;
    [SerializeField] private float pickupHeight = 0.5f;
    [SerializeField] private float pickupPunchScale = 1.2f;

    [Header("Spawn Impact")]
    [SerializeField] private GameObject spawnImpactPrefab;

    [Header("Landing Bounce")]
    [SerializeField] private float bounceHeight = 0.25f;
    [SerializeField] private float bounceDuration = 0.3f;
    [SerializeField] private float squashAmount = 0.8f;

    private Rigidbody rb;
    private Collider packageCollider;

    private bool isBeingPickedUp;
    private bool hasLanded;
    public bool HasLanded => hasLanded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        packageCollider = GetComponent<Collider>();
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (hasLanded || isBeingPickedUp)
            return;

        if (!collision.gameObject.CompareTag("Ground"))
            return;

        hasLanded = true;

        if (SFXManager.Instance != null)
            SFXManager.Instance.PlayPackageLanding();

        if (spawnImpactPrefab != null)
        {
            ContactPoint contact = collision.contacts[0];

            Instantiate(
                spawnImpactPrefab,
                contact.point,
                Quaternion.identity
            );
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        StartCoroutine(LandingBounce());

        Debug.Log("¡El paquete ha aterrizado!");
    }

    private IEnumerator LandingBounce()
    {
        Vector3 originalPosition = transform.position;
        Vector3 originalScale = transform.localScale;

        float elapsed = 0f;
        float halfDuration = bounceDuration * 0.5f;

        // Primera fase: compresión contra el suelo.
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / halfDuration);

            float squash = Mathf.Lerp(1f, squashAmount, t);

            transform.localScale = new Vector3(
                originalScale.x * 1.1f,
                originalScale.y * squash,
                originalScale.z * 1.1f
            );

            yield return null;
        }

        // Segunda fase: pequeño salto y recuperación.
        elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / halfDuration);

            float height = Mathf.Sin(t * Mathf.PI) * bounceHeight;

            transform.position = originalPosition + Vector3.up * height;

            float scale = Mathf.Lerp(squashAmount, 1f, t);

            transform.localScale = new Vector3(
                originalScale.x,
                originalScale.y * scale,
                originalScale.z
            );

            yield return null;
        }

        transform.position = originalPosition;
        transform.localScale = originalScale;
    }


    public void PickUp(Transform packageSocket)
    {
        if (isBeingPickedUp) return;
        if (packageSocket == null) return;

        isBeingPickedUp = true;

        if (SFXManager.Instance != null)
            SFXManager.Instance.PlayPickup();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        if (packageCollider != null)
            packageCollider.enabled = false;

        StartCoroutine(PickupAnimation(packageSocket));
    }

    private IEnumerator PickupAnimation(Transform packageSocket)
    {
        Vector3 startPosition = transform.position;
        Vector3 startScale = transform.localScale;

        if (pickupParticles != null)
        {
            pickupParticles.transform.position =
                pickupEffectPoint != null
                ? pickupEffectPoint.position
                : transform.position;

            pickupParticles.Play();
        }

        float elapsed = 0f;

        while (elapsed < pickupDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / pickupDuration);

            float height = Mathf.Sin(t * Mathf.PI) * pickupHeight;

            Vector3 targetPosition = Vector3.Lerp(
                startPosition,
                packageSocket.position,
                t
            );

            transform.position = targetPosition + Vector3.up * height;

            float punch = Mathf.Sin(t * Mathf.PI) *
                          (pickupPunchScale - 1f);

            float scale = Mathf.Lerp(1f, 0f, t) + punch;
            transform.localScale = startScale * scale;

            yield return null;
        }

        transform.SetParent(packageSocket);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = startScale;

        if (pickupParticles != null)
            pickupParticles.Stop();
    }

    public void Drop()
    {
        transform.SetParent(null);

        if (packageCollider != null)
            packageCollider.enabled = true;

        if (rb != null)
            rb.isKinematic = true;

        isBeingPickedUp = false;
    }
}
