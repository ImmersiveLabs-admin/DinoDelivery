using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Package Settings")]
    [SerializeField] private Transform packageSocket;
    [SerializeField] private float interactionRange = 2f;

    [Header("Visual Feedback")]
    [SerializeField] private FeedbackAnimator feedbackAnimator;

    [Header("Delivery Effect")]
    [SerializeField] private GameObject deliveryEffectPrefab;

    private PackageController nearbyPackage;
    private PackageController carriedPackage;
    private DeliveryZone nearbyDeliveryZone;


    private void Update()
    {
        if (Time.timeScale == 0f) return;

        if (Keyboard.current == null) return;

        // Detectar paquetes cercanos
        FindNearbyPackage();

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (carriedPackage != null)
                TryDeliverPackage();
            else
                TryPickupPackage();
        }
    }
    private void Start()
    {
        if (feedbackAnimator == null)
        {
            feedbackAnimator =
                FindFirstObjectByType<FeedbackAnimator>();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        DeliveryZone zone = other.GetComponent<DeliveryZone>();

        if (zone != null)
            nearbyDeliveryZone = zone;
    }

    private void OnTriggerExit(Collider other)
    {
        DeliveryZone zone = other.GetComponent<DeliveryZone>();

        if (zone != null && nearbyDeliveryZone == zone)
            nearbyDeliveryZone = null;
    }

    private void FindNearbyPackage()
    {
        if (carriedPackage != null)
        {
            nearbyPackage = null;
            return;
        }

        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            interactionRange
        );

        nearbyPackage = null;

        foreach (Collider hit in hits)
        {
            PackageController package =
                hit.GetComponent<PackageController>();

            if (package != null)
            {
                nearbyPackage = package;
                break;
            }
        }
    }

    private void TryPickupPackage()
    {
        if (nearbyPackage == null) return;

        carriedPackage = nearbyPackage;
        nearbyPackage = null;

        carriedPackage.PickUp(packageSocket);

        PackageSpawner spawner =
    FindFirstObjectByType<PackageSpawner>();

        if (spawner != null)
        {
            spawner.PackagePickedUp();
        }
        Debug.Log("¡Paquete recogido!");
    }


    private void TryDeliverPackage()
    {
        if (nearbyDeliveryZone == null)
        {
            Debug.Log("No estás dentro de una zona de entrega.");
            return;
        }

        if (OrderManager.Instance == null)
        {
            Debug.LogError("No se encontró OrderManager.");
            return;
        }

        bool success = OrderManager.Instance.TryCompleteOrder(
            nearbyDeliveryZone
        );

        if (!success)
        {
            Debug.Log("La entrega no corresponde al pedido actual.");
            return;
        }

        if (SFXManager.Instance != null)
            SFXManager.Instance.PlayDelivery();

        // Obtener las recompensas del pedido que acabamos de completar.
        int earnedPoints = OrderManager.Instance.LastCompletedPoints;
        float earnedTimeBonus = OrderManager.Instance.LastCompletedTimeBonus;

        // Efecto visual de entrega.
        if (deliveryEffectPrefab != null)
        {
            Vector3 effectPosition =
                nearbyDeliveryZone.transform.position + Vector3.up * 1.2f;

            Instantiate(
                deliveryEffectPrefab,
                effectPosition,
                Quaternion.identity
            );
        }

        // Mostrar los puntos correspondientes.
        if (feedbackAnimator != null)
        {
            feedbackAnimator.ShowDeliveryFeedback(earnedPoints);
        }

        // Añadir la bonificación de tiempo.
        TimerManager timer = FindFirstObjectByType<TimerManager>();

        if (timer != null)
        {
            timer.AddBonusTime(earnedTimeBonus);
        }

        Destroy(carriedPackage.gameObject);
        carriedPackage = null;

        // Preparar el siguiente paquete.
        PackageSpawner spawner =
            FindFirstObjectByType<PackageSpawner>();

        if (spawner != null)
        {
            spawner.PackageDelivered();
            spawner.SpawnPackage();
        }
    }


    public bool HasPackage()
    {
        return carriedPackage != null;
    }
}
