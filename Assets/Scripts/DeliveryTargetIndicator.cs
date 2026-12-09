using UnityEngine;

public class DeliveryTargetIndicator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject markerPrefab;

    [SerializeField] private OffscreenPackageIndicator offscreenIndicator;

    [Header("Marker Position")]
    [SerializeField] private float heightOffset = 3f;

    [Header("Package Detection")]
    [SerializeField] private PlayerInteraction playerInteraction;

    private bool wasCarryingPackage = false;

    private GameObject currentMarker;
    private DeliveryZone currentTarget;

    private void Start()
    {
        UpdateTarget();
        if (playerInteraction == null)
            playerInteraction = FindFirstObjectByType<PlayerInteraction>();
    }

    private void Update()
    {
        if (OrderManager.Instance == null)
            return;

        DeliveryZone newTarget =
            OrderManager.Instance.ActiveDeliveryZone;

        if (newTarget != currentTarget)
        {
            UpdateTarget();
        }

        bool isCarryingPackage =
    playerInteraction != null &&
    playerInteraction.HasPackage();

        if (isCarryingPackage != wasCarryingPackage)
        {
            wasCarryingPackage = isCarryingPackage;
            UpdateOffscreenIndicator();
        }
    }

    private void UpdateTarget()
    {
        if (OrderManager.Instance == null)
            return;

        currentTarget = OrderManager.Instance.ActiveDeliveryZone;

        UpdateOffscreenIndicator();

        if (currentMarker != null)
        {
            Destroy(currentMarker);
            currentMarker = null;
        }

        if (currentTarget == null || markerPrefab == null)
            return;

        Vector3 markerPosition =
            currentTarget.transform.position +
            Vector3.up * heightOffset;

        currentMarker = Instantiate(
            markerPrefab,
            markerPosition,
            Quaternion.identity,
            currentTarget.transform
        );
    }

    private void OnDestroy()
    {
        if (currentMarker != null)
            Destroy(currentMarker);
    }
    private void UpdateOffscreenIndicator()
    {
        if (offscreenIndicator == null)
            return;

        if (wasCarryingPackage && currentTarget != null)
            offscreenIndicator.SetTarget(currentTarget.transform);
        else
            offscreenIndicator.ClearTarget();
    }
}