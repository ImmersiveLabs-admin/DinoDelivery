
using UnityEngine;

public class MeteoriteController : MonoBehaviour
{
    [Header("Impact Effect")]
    [SerializeField] private GameObject impactEffectPrefab;

    [Header("Impact Settings")]
    [SerializeField] private float destroyDelay = 0.1f;

    [Header("Dangerous Meteorite")]
    [SerializeField] private float impactRadius = 6f;
    [SerializeField] private float knockbackForce = 9f;
    [SerializeField] private float upwardForce = 3f;

    [Header("Camera Shake")]
    [SerializeField] private CameraShake cameraShake;

    [Header("Damage Feedback")]
    [SerializeField] private PlayerDamageFeedback damageFeedback;

    [Header("Hit Pause")]
    [SerializeField] private float hitPauseDuration = 0.07f;

    public bool IsDangerous { get; private set; }

    private bool hasImpacted = false;
    private GameObject warningMarker;

    private void Awake()
    {
        if (cameraShake == null)
        {
            cameraShake = FindFirstObjectByType<CameraShake>();
        }
    }

    public void SetDangerous(bool dangerous)
    {
        IsDangerous = dangerous;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasImpacted)
            return;

        if (!collision.gameObject.CompareTag("Ground"))
            return;

        hasImpacted = true;

        if (SFXManager.Instance != null)
        {
            if (IsDangerous)
                SFXManager.Instance.PlayDangerousMeteorite();
            else
                SFXManager.Instance.PlayMeteoriteImpact();
        }

        if (warningMarker != null)
        {
            Destroy(warningMarker);
        }

        ContactPoint contact = collision.GetContact(0);
        Vector3 impactPosition = contact.point;

        // Efecto visual
        if (impactEffectPrefab != null)
        {
            Instantiate(
                impactEffectPrefab,
                impactPosition,
                Quaternion.identity
            );
        }

        // Comprobar si el meteorito es peligroso
        if (IsDangerous)
        {
            ApplyPlayerKnockback(impactPosition);
        }

        Debug.Log(
            IsDangerous
            ? "¡Impacto de meteorito peligroso!"
            : "¡Impacto de meteorito ambiental!"
        );

        Destroy(gameObject, destroyDelay);
    }

    public void SetWarningMarker(GameObject marker)
    {
        warningMarker = marker;
    }

    private void ApplyPlayerKnockback(Vector3 impactPosition)
    {
        PlayerController player =
            FindFirstObjectByType<PlayerController>();

        if (player == null)
            return;

        float distance = Vector3.Distance(
            player.transform.position,
            impactPosition
        );

        if (distance > impactRadius)
            return;

        // Flash visual de daño
        if (damageFeedback == null)
        {
            damageFeedback =
                player.GetComponent<PlayerDamageFeedback>();
        }

        if (damageFeedback != null)
        {
            damageFeedback.PlayDamageFlash();
        }

        // Hit Pause
        player.ApplyHitPause(hitPauseDuration);

        Vector3 direction =
            player.transform.position - impactPosition;

        player.ApplyKnockback(
            direction,
            knockbackForce,
            upwardForce
        );

        // Camera Shake
        if (cameraShake != null)
        {
            float shakeIntensity = Mathf.Lerp(
                0.08f,
                0.25f,
                1f - (distance / impactRadius)
            );

            cameraShake.Shake(0.3f, shakeIntensity);
        }

        Debug.Log("¡El jugador recibió el impacto!");
    }
}
