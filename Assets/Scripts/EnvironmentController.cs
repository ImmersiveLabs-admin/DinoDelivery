using UnityEngine;

public class EnvironmentController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TimerManager timerManager;
    [SerializeField] private Light directionalLight;

    [Header("Time Thresholds")]
    [SerializeField] private float warningTime = 30f;
    [SerializeField] private float criticalTime = 10f;

    [Header("Sky Colors")]
    [SerializeField]
    private Color normalSkyTint =
        new Color(0.5f, 0.5f, 0.5f);

    [SerializeField]
    private Color warningSkyTint =
        new Color(0.85f, 0.35f, 0.2f);

    [SerializeField]
    private Color criticalSkyTint =
        new Color(0.35f, 0.08f, 0.12f);

    [Header("Light Colors")]
    [SerializeField]
    private Color normalLightColor =
        new Color(1f, 0.95f, 0.85f);

    [SerializeField]
    private Color warningLightColor =
        new Color(1f, 0.45f, 0.2f);

    [SerializeField]
    private Color criticalLightColor =
        new Color(0.65f, 0.15f, 0.12f);

    [Header("Light Intensity")]
    [SerializeField] private float normalIntensity = 1f;
    [SerializeField] private float warningIntensity = 0.8f;
    [SerializeField] private float criticalIntensity = 0.5f;

    [Header("Ambient Lighting")]
    [SerializeField]
    private Color normalAmbientColor =
        new Color(0.55f, 0.55f, 0.55f);

    [SerializeField]
    private Color warningAmbientColor =
        new Color(0.35f, 0.2f, 0.18f);

    [SerializeField]
    private Color criticalAmbientColor =
        new Color(0.12f, 0.06f, 0.08f);


    [Header("Fog Settings")]
    [SerializeField] private float normalFogDensity = 0f;
    [SerializeField] private float warningFogDensity = 0.008f;
    [SerializeField] private float criticalFogDensity = 0.025f;

    [SerializeField]
    private Color normalFogColor =
        new Color(0.65f, 0.75f, 0.85f);

    [SerializeField]
    private Color warningFogColor =
        new Color(0.8f, 0.35f, 0.2f);

    [SerializeField]
    private Color criticalFogColor =
        new Color(0.3f, 0.06f, 0.08f);

    [Header("Ash Particles")]
    [SerializeField] private ParticleSystem ashParticleSystem;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float normalAshEmission = 10f;
    [SerializeField] private float warningAshEmission = 60f;
    [SerializeField] private float criticalAshEmission = 150f;

    [SerializeField]
    private Color normalAshColor =
    new Color(0.65f, 0.65f, 0.65f);

    [SerializeField]
    private Color warningAshColor =
        new Color(1f, 0.4f, 0.1f);

    [SerializeField]
    private Color criticalAshColor =
        new Color(1f, 0.12f, 0.03f);

    private Material skyboxMaterial;

    private void Start()
    {
        if (timerManager == null)
            timerManager = FindFirstObjectByType<TimerManager>();

        if (directionalLight == null)
            directionalLight = RenderSettings.sun;

        if (timerManager == null)
        {
            Debug.LogError(
                "EnvironmentController no encuentra TimerManager."
            );
            return;
        }

        if (directionalLight == null)
        {
            Debug.LogError(
                "EnvironmentController no encuentra Directional Light."
            );
            return;
        }

        if (RenderSettings.skybox == null)
        {
            Debug.LogError(
                "No hay un Skybox Material asignado."
            );
            return;
        }

        skyboxMaterial = new Material(RenderSettings.skybox);
        RenderSettings.skybox = skyboxMaterial;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;

        UpdateEnvironment();
    }

    private void Update()
    {
        if (timerManager == null || skyboxMaterial == null)
            return;

        UpdateEnvironment();
    }


    private void UpdateEnvironment()
    {
        float remainingTime = timerManager.CurrentTime;

        Color skyTint;
        Color lightColor;
        Color ambientColor;
        float lightIntensity;
        Color fogColor;
        float fogDensity;
        float ashEmission;
        Color ashColor;

        if (remainingTime > warningTime)
        {
            // ETAPA 1: Ambiente normal
            skyTint = normalSkyTint;
            lightColor = normalLightColor;
            ambientColor = normalAmbientColor;
            lightIntensity = normalIntensity;
            fogColor = normalFogColor;
            fogDensity = normalFogDensity;
            ashEmission = normalAshEmission;
            ashColor = normalAshColor;
        }
        else if (remainingTime > criticalTime)
        {
            // ETAPA 2: La extinción se aproxima
            float warningProgress = Mathf.InverseLerp(
                warningTime,
                criticalTime,
                remainingTime
            );

            warningProgress = 1f - warningProgress;

            skyTint = Color.Lerp(
                normalSkyTint,
                warningSkyTint,
                warningProgress
            );

            lightColor = Color.Lerp(
                normalLightColor,
                warningLightColor,
                warningProgress
            );

            ambientColor = Color.Lerp(
                normalAmbientColor,
                warningAmbientColor,
                warningProgress
            );

            lightIntensity = Mathf.Lerp(
                normalIntensity,
                warningIntensity,
                warningProgress
            );

            fogColor = Color.Lerp(
                normalFogColor,
                warningFogColor,
                warningProgress
            );

            fogDensity = Mathf.Lerp(
                normalFogDensity,
                warningFogDensity,
                warningProgress
            );

            ashEmission = Mathf.Lerp(
                normalAshEmission,
                warningAshEmission,
                warningProgress
            );

            ashColor = Color.Lerp(
                normalAshColor,
                warningAshColor,
                warningProgress
            );
        }
        else
        {
            // ETAPA 3: Extinción inminente
            float criticalProgress = Mathf.InverseLerp(
                criticalTime,
                0f,
                remainingTime
            );

            criticalProgress = 1f - criticalProgress;

            skyTint = Color.Lerp(
                warningSkyTint,
                criticalSkyTint,
                criticalProgress
            );

            lightColor = Color.Lerp(
                warningLightColor,
                criticalLightColor,
                criticalProgress
            );

            ambientColor = Color.Lerp(
                warningAmbientColor,
                criticalAmbientColor,
                criticalProgress
            );

            lightIntensity = Mathf.Lerp(
                warningIntensity,
                criticalIntensity,
                criticalProgress
            );

            fogColor = Color.Lerp(
                warningFogColor,
                criticalFogColor,
                criticalProgress
            );

            fogDensity = Mathf.Lerp(
                warningFogDensity,
                criticalFogDensity,
                criticalProgress
            );

            ashEmission = Mathf.Lerp(
                warningAshEmission,
                criticalAshEmission,
                criticalProgress
            );

            ashColor = Color.Lerp(
                warningAshColor,
                criticalAshColor,
                criticalProgress
            );
        }

        if (skyboxMaterial.HasProperty("_SkyTint"))
        {
            skyboxMaterial.SetColor("_SkyTint", skyTint);
        }

        directionalLight.color = lightColor;
        directionalLight.intensity = lightIntensity;

        RenderSettings.ambientLight = ambientColor;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = fogDensity;

        if (ashParticleSystem != null)
        {
            var emission = ashParticleSystem.emission;
            emission.rateOverTime = ashEmission;

            var main = ashParticleSystem.main;
            main.startColor = ashColor;
        }
    }
    private void LateUpdate()
    {
        if (playerTransform == null || ashParticleSystem == null)
            return;

        Vector3 targetPosition = playerTransform.position;

        targetPosition.y = 8f;

        ashParticleSystem.transform.position = targetPosition;
    }
}
