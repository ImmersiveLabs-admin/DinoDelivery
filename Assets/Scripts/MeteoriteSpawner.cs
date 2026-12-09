using UnityEngine;
using System.Collections;

public class MeteoriteSpawner : MonoBehaviour
{
    [Header("Meteorite")]
    [SerializeField] private GameObject meteoritePrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 12f;
    [SerializeField] private float spawnHeight = 25f;
    [SerializeField] private float spawnAreaSize = 22f;

    [Header("Dangerous Meteorites")]
    [Range(0f, 1f)]
    [SerializeField] private float dangerousMeteoriteChance = 0.25f;

    [SerializeField] private float minDistanceFromPlayer = 5f;
    [SerializeField] private float maxDistanceFromPlayer = 10f;

    [Header("Warning Marker")]
    [SerializeField] private GameObject warningMarkerPrefab;
    [SerializeField] private float warningMarkerHeight = 0.05f;

    [Header("Progressive Difficulty")]
    [SerializeField] private float mediumTimeThreshold = 60f;
    [SerializeField] private float highTimeThreshold = 30f;

    [SerializeField] private float mediumSpawnInterval = 8f;
    [SerializeField] private float highSpawnInterval = 5f;

    [SerializeField] private float mediumDangerChance = 0.35f;
    [SerializeField] private float highDangerChance = 0.45f;

    private TimerManager timerManager;

    [Header("References")]
    [SerializeField] private Transform player;

    private void Start()
    {
        if (meteoritePrefab == null)
        {
            Debug.LogError("Meteorite Prefab no está asignado.");
            return;
        }

        if (player == null)
        {
            Debug.LogError("Player no está asignado.");
            return;
        }

        timerManager = FindFirstObjectByType<TimerManager>();

        if (timerManager == null)
        {
            Debug.LogError("MeteoriteSpawner no encuentra TimerManager.");
            return;
        }

        StartCoroutine(SpawnRoutine());
    }


    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            float currentInterval = GetCurrentSpawnInterval();

            yield return new WaitForSeconds(currentInterval);

            SpawnMeteorite();
        }
    }

    private float GetCurrentSpawnInterval()
    {
        float remainingTime = timerManager.CurrentTime;

        if (remainingTime <= highTimeThreshold)
            return highSpawnInterval;

        if (remainingTime <= mediumTimeThreshold)
            return mediumSpawnInterval;

        return spawnInterval;
    }


    private void SpawnMeteorite()
    {
        Vector3 spawnPosition;

        float currentDangerChance = GetCurrentDangerChance();

        bool isDangerous =
            Random.value < currentDangerChance;

        if (isDangerous)
        {
            spawnPosition = GetPositionNearPlayer();
        }
        else
        {
            spawnPosition = GetRandomMapPosition();
        }

        GameObject meteorite = Instantiate(
            meteoritePrefab,
            spawnPosition,
            Random.rotation
        );

        MeteoriteController controller =
            meteorite.GetComponent<MeteoriteController>();

        if (controller != null)
        {
            controller.SetDangerous(isDangerous);
        }

        // Crear señal solamente para meteoritos peligrosos
        if (isDangerous && warningMarkerPrefab != null)
        {
            Vector3 groundPosition;

            if (TryGetGroundPosition(spawnPosition, out groundPosition))
            {
                GameObject marker = Instantiate(
                    warningMarkerPrefab,
                    groundPosition + Vector3.up * warningMarkerHeight,
                    Quaternion.identity
                );

                if (controller != null)
                {
                    controller.SetWarningMarker(marker);
                }
            }
        }

        Debug.Log(
            isDangerous
            ? "¡Meteorito peligroso! ¡Busca la señal!"
            : "¡Meteorito ambiental cayendo!"
        );
    }

    private float GetCurrentDangerChance()
    {
        float remainingTime = timerManager.CurrentTime;

        if (remainingTime <= highTimeThreshold)
            return highDangerChance;

        if (remainingTime <= mediumTimeThreshold)
            return mediumDangerChance;

        return dangerousMeteoriteChance;
    }

    private bool TryGetGroundPosition(
        Vector3 position,
        out Vector3 groundPosition)
    {
        RaycastHit[] hits = Physics.RaycastAll(
            position,
            Vector3.down,
            100f
        );

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.CompareTag("Ground"))
            {
                groundPosition = hit.point;
                return true;
            }
        }

        groundPosition = Vector3.zero;

        Debug.LogWarning(
            "No se encontró el suelo para colocar la señal."
        );

        return false;
    }


    private Vector3 GetRandomMapPosition()
    {
        return new Vector3(
            Random.Range(-spawnAreaSize, spawnAreaSize),
            spawnHeight,
            Random.Range(-spawnAreaSize, spawnAreaSize)
        );
    }

    private Vector3 GetPositionNearPlayer()
    {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;

        float distance = Random.Range(
            minDistanceFromPlayer,
            maxDistanceFromPlayer
        );

        Vector3 position = player.position + new Vector3(
            randomDirection.x * distance,
            0f,
            randomDirection.y * distance
        );

        position.y = spawnHeight;

        return position;
    }
}
