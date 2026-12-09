using System.Collections;
using UnityEngine;

public class PackageSpawner : MonoBehaviour
{
    [Header("Package Prefabs")]
    [SerializeField] private GameObject packagePrefab;
    [SerializeField] private GameObject specialPackagePrefab;
    [SerializeField] private GameObject urgentPackagePrefab;

    [Header("Spawn Area")]
    [SerializeField] private float areaSize = 22f;
    [SerializeField] private float spawnHeight = 12f;

    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayer = ~0;
    [SerializeField] private float raycastDistance = 30f;

    [Header("Indicator")]
    [SerializeField] private OffscreenPackageIndicator offscreenIndicator;

    [Header("Landing Marker")]
    [SerializeField] private GameObject landingMarkerPrefab;

    private GameObject currentPackage;
    private GameObject currentLandingMarker;

    [Header("Urgent Package Timer")]
    [SerializeField] private float urgentTimeLimit = 25f;

    private float urgentTimeRemaining;
    private bool urgentTimerRunning;

    public float UrgentTimeRemaining => urgentTimeRemaining;
    public event System.Action<float> OnUrgentTimerUpdated;

    private IEnumerator Start()
    {
        // Esperamos a que OrderManager genere el primer pedido.
        yield return null;

        SpawnPackage();
    }

    private void Update()
    {
        if (!urgentTimerRunning)
            return;

        urgentTimeRemaining -= Time.deltaTime;

        if (urgentTimeRemaining < 0f)
            urgentTimeRemaining = 0f;

        OnUrgentTimerUpdated?.Invoke(urgentTimeRemaining);

        if (urgentTimeRemaining <= 0f)
        {
            ExpireUrgentPackage();
        }
    }

    public void SpawnPackage()
    {
        if (currentPackage != null)
            return;

        GameObject selectedPrefab = GetPackagePrefab();

        if (selectedPrefab == null)
        {
            Debug.LogError("No hay un Prefab asignado para este tipo de paquete.");
            return;
        }

        Vector3 spawnPosition = new Vector3(
            Random.Range(-areaSize, areaSize),
            spawnHeight,
            Random.Range(-areaSize, areaSize)
        );

        RaycastHit hit;

        if (Physics.Raycast(
            spawnPosition,
            Vector3.down,
            out hit,
            raycastDistance,
            groundLayer))
        {
            spawnPosition = hit.point + Vector3.up * 8f;
        }
        else
        {
            Debug.LogWarning("No se encontró el suelo para el paquete.");
            return;
        }

        currentPackage = Instantiate(
            selectedPrefab,
            spawnPosition,
            Quaternion.identity
        );

        // Crear marcador de aterrizaje.
        if (landingMarkerPrefab != null)
        {
            currentLandingMarker = Instantiate(
                landingMarkerPrefab,
                hit.point,
                Quaternion.identity
            );

            PackageLandingMarker marker =
                currentLandingMarker.GetComponent<PackageLandingMarker>();

            if (marker != null)
            {
                marker.SetTarget(currentPackage.transform);
            }
            else
            {
                Debug.LogError(
                    "El prefab LandingMarker no tiene el componente PackageLandingMarker."
                );

                Destroy(currentLandingMarker);
                currentLandingMarker = null;
            }
        }

        if (OrderManager.Instance != null &&
            OrderManager.Instance.ActivePackageType == PackageType.Urgent)
        {
            urgentTimeRemaining = urgentTimeLimit;
            urgentTimerRunning = true;

            OnUrgentTimerUpdated?.Invoke(urgentTimeRemaining);

            if (SFXManager.Instance != null)
                SFXManager.Instance.PlayUrgentPackage();
        }
        else
        {
            urgentTimerRunning = false;
            urgentTimeRemaining = 0f;

            OnUrgentTimerUpdated?.Invoke(0f);
        }

        if (offscreenIndicator != null)
            offscreenIndicator.SetTarget(currentPackage.transform);

        Debug.Log(
            "¡Paquete generado! Tipo: " +
            OrderManager.Instance.ActivePackageType
        );
    }

    private GameObject GetPackagePrefab()
    {
        if (OrderManager.Instance == null)
            return packagePrefab;

        switch (OrderManager.Instance.ActivePackageType)
        {
            case PackageType.Special:
                return specialPackagePrefab != null
                    ? specialPackagePrefab
                    : packagePrefab;

            case PackageType.Urgent:
                return urgentPackagePrefab != null
                    ? urgentPackagePrefab
                    : packagePrefab;

            default:
                return packagePrefab;
        }
    }

    private void ClearLandingMarker()
    {
        if (currentLandingMarker != null)
        {
            Destroy(currentLandingMarker);
            currentLandingMarker = null;
        }
    }

    public void PackageDelivered()
    {
        currentPackage = null;

        ClearLandingMarker();

        urgentTimerRunning = false;
        urgentTimeRemaining = 0f;

        OnUrgentTimerUpdated?.Invoke(0f);

        if (offscreenIndicator != null)
        {
            offscreenIndicator.ClearTarget();
        }
    }

    public void PackagePickedUp()
    {
        ClearLandingMarker();

        if (offscreenIndicator != null)
            offscreenIndicator.ClearTarget();
    }

    private void ExpireUrgentPackage()
    {
        urgentTimerRunning = false;

        Debug.Log("¡Se agotó el tiempo del pedido urgente!");

        if (currentPackage != null)
        {
            Destroy(currentPackage);
            currentPackage = null;
        }

        ClearLandingMarker();

        if (offscreenIndicator != null)
        {
            offscreenIndicator.ClearTarget();
        }

        if (OrderManager.Instance != null)
        {
            OrderManager.Instance.ExpireUrgentOrder();
        }

        SpawnPackage();
    }
}