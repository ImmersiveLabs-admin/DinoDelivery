using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;

    [Header("Pickup")]
    [SerializeField] private AudioClip pickupSound;

    [Header("Delivery")]
    [SerializeField] private AudioClip deliverySound;

    [Header("Package Landing")]
    [SerializeField] private AudioClip packageLandingSound;

    [Header("Meteorite")]
    [SerializeField] private AudioClip meteoriteImpactSound;

    [Header("Dangerous Meteorite")]
    [SerializeField] private AudioClip dangerousMeteoriteSound;

    [Header("Player")]
    [SerializeField] private AudioClip jumpSound;

    [Header("Player Landing")]
    [SerializeField] private AudioClip playerLandingSound;

    [Header("Running")]
    [SerializeField] private AudioSource runningAudioSource;
    [SerializeField] private AudioClip runningSound;

    [Header("Urgent Package")]
    [SerializeField] private AudioClip urgentPackageSound;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public void PlayPickup()
    {
        PlaySound(pickupSound);
    }

    public void PlayDelivery()
    {
        PlaySound(deliverySound);
    }
    public void PlayPackageLanding()
    {
        PlaySound(packageLandingSound);
    }

    public void PlayMeteoriteImpact()
    {
        PlaySound(meteoriteImpactSound);
    }

    public void PlayDangerousMeteorite()
    {
        PlaySound(dangerousMeteoriteSound);
    }
    public void PlayJump()
    {
        PlaySound(jumpSound);
    }
    public void PlayPlayerLanding()
    {
        PlaySound(playerLandingSound);
    }

    public void SetRunningSound(bool isRunning)
    {
        if (runningAudioSource == null || runningSound == null)
            return;

        if (isRunning)
        {
            if (!runningAudioSource.isPlaying)
            {
                runningAudioSource.clip = runningSound;
                runningAudioSource.loop = true;
                runningAudioSource.Play();
            }
        }
        else
        {
            if (runningAudioSource.isPlaying)
                runningAudioSource.Stop();
        }
    }
    public void PlayUrgentPackage()
    {
        PlaySound(urgentPackageSound);
    }
    private void PlaySound(AudioClip clip)
    {
        if (clip == null || audioSource == null)
            return;

        audioSource.PlayOneShot(clip);
    }
}