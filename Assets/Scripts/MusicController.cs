using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TimerManager timerManager;
    [SerializeField] private AudioClip musicClip;

    [Header("Music Speed")]
    [SerializeField] private float normalPitch = 1f;
    [SerializeField] private float warningPitch = 1.15f;
    [SerializeField] private float criticalPitch = 1.3f;

    [Header("Timer Thresholds")]
    [SerializeField] private float warningTime = 30f;
    [SerializeField] private float criticalTime = 10f;

    [Header("Transition")]
    [SerializeField] private float pitchSmoothSpeed = 2f;

    private AudioSource audioSource;
    private float targetPitch;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (timerManager == null)
            timerManager = FindObjectOfType<TimerManager>();

        if (timerManager == null)
        {
            Debug.LogError("MusicController: No se encontró TimerManager.");
            return;
        }

        if (musicClip == null)
        {
            Debug.LogError("MusicController: No hay música asignada.");
            return;
        }

        audioSource.clip = musicClip;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.pitch = normalPitch;

        targetPitch = normalPitch;

        audioSource.Play();
    }

    private void Update()
    {
        if (timerManager == null || !audioSource.isPlaying)
            return;

        float remainingTime = timerManager.CurrentTime;

        if (remainingTime > warningTime)
        {
            targetPitch = normalPitch;
        }
        else if (remainingTime > criticalTime)
        {
            targetPitch = warningPitch;
        }
        else
        {
            targetPitch = criticalPitch;
        }

        audioSource.pitch = Mathf.Lerp(
            audioSource.pitch,
            targetPitch,
            pitchSmoothSpeed * Time.unscaledDeltaTime
        );
    }
}