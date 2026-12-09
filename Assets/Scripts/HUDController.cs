using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("Order UI")]
    [SerializeField] private TMP_Text orderDestinationText;

    [Header("Score UI")]
    [SerializeField] private TMP_Text scoreValueText;

    [Header("Timer UI")]
    [SerializeField] private TMP_Text timerValueText;

    [Header("Timer Warning Settings")]
    [SerializeField] private float warningThreshold = 30f;
    [SerializeField] private float criticalThreshold = 10f;

    [SerializeField]
    private Color warningColor =
        new Color(1f, 0.55f, 0.1f);

    [SerializeField]
    private Color criticalColor =
        new Color(1f, 0.1f, 0.1f);

    [SerializeField] private float warningPulseSpeed = 4f;
    [SerializeField] private float criticalPulseSpeed = 9f;

    [SerializeField] private float warningPulseAmount = 0.08f;
    [SerializeField] private float criticalPulseAmount = 0.16f;

    [Header("Urgent Order UI")]
    [SerializeField] private GameObject urgentTimerPanel;
    [SerializeField] private TMP_Text urgentTimerText;

    private OrderManager orderManager;
    private TimerManager timerManager;
    private PackageSpawner packageSpawner;

    private Color originalTimerColor;
    private Vector3 originalTimerScale;

    private float currentPulseSpeed;
    private float currentPulseAmount;
    private bool timerWarningActive;

    private void Start()
    {
        orderManager = OrderManager.Instance;
        timerManager = FindFirstObjectByType<TimerManager>();
        packageSpawner = FindFirstObjectByType<PackageSpawner>();

        if (orderManager == null)
        {
            Debug.LogError("HUDController no encuentra OrderManager.");
            return;
        }

        if (timerManager == null)
        {
            Debug.LogError("HUDController no encuentra TimerManager.");
            return;
        }

        if (packageSpawner == null)
        {
            Debug.LogError("HUDController no encuentra PackageSpawner.");
            return;
        }

        if (timerValueText != null)
        {
            originalTimerColor = timerValueText.color;
            originalTimerScale = timerValueText.transform.localScale;
        }

        orderManager.OnHUDUpdated += RefreshHUD;
        timerManager.OnTimerUpdated += RefreshTimer;
        packageSpawner.OnUrgentTimerUpdated += RefreshUrgentTimer;

        RefreshHUD();
        RefreshTimer();
        RefreshUrgentTimer(packageSpawner.UrgentTimeRemaining);
    }

    private void Update()
    {
        if (!timerWarningActive || timerValueText == null)
            return;

        float pulse = 1f +
            Mathf.Sin(Time.time * currentPulseSpeed) *
            currentPulseAmount;

        timerValueText.transform.localScale =
            originalTimerScale * pulse;
    }

    private void OnDestroy()
    {
        if (orderManager != null)
            orderManager.OnHUDUpdated -= RefreshHUD;

        if (timerManager != null)
            timerManager.OnTimerUpdated -= RefreshTimer;

        if (packageSpawner != null)
            packageSpawner.OnUrgentTimerUpdated -= RefreshUrgentTimer;
    }

    private void RefreshHUD()
    {
        if (orderManager == null) return;

        if (orderManager.ActiveDeliveryZone != null)
        {
            Transform house =
                orderManager.ActiveDeliveryZone.transform.parent;

            string destinationName = house != null
                ? house.name
                : orderManager.ActiveDeliveryZone.gameObject.name;

            orderDestinationText.text =
                destinationName.Replace("_", " ");
        }

        scoreValueText.text = orderManager.Score.ToString();
    }

    private void RefreshTimer()
    {
        if (timerManager == null || timerValueText == null)
            return;

        int totalSeconds =
            Mathf.CeilToInt(timerManager.CurrentTime);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerValueText.text =
            minutes.ToString("00") + ":" +
            seconds.ToString("00");

        if (timerManager.CurrentTime <= criticalThreshold)
        {
            timerWarningActive = true;
            timerValueText.color = criticalColor;

            currentPulseSpeed = criticalPulseSpeed;
            currentPulseAmount = criticalPulseAmount;
        }
        else if (timerManager.CurrentTime <= warningThreshold)
        {
            timerWarningActive = true;
            timerValueText.color = warningColor;

            currentPulseSpeed = warningPulseSpeed;
            currentPulseAmount = warningPulseAmount;
        }
        else
        {
            timerWarningActive = false;

            timerValueText.color = originalTimerColor;
            timerValueText.transform.localScale =
                originalTimerScale;
        }
    }

    private void RefreshUrgentTimer(float remainingTime)
    {
        if (urgentTimerPanel == null || urgentTimerText == null)
            return;

        bool isUrgent =
            orderManager != null &&
            orderManager.ActivePackageType == PackageType.Urgent &&
            remainingTime > 0f;

        urgentTimerPanel.SetActive(isUrgent);

        if (!isUrgent)
            return;

        int seconds = Mathf.CeilToInt(remainingTime);

        urgentTimerText.text =
            "URGENT DELIVERY: " +
            seconds.ToString("00") + "s";
    }
}
