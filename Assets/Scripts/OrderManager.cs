
using System.Collections.Generic;
using UnityEngine;

public enum PackageType
{
    Normal,
    Special,
    Urgent
}

public class OrderManager : MonoBehaviour
{
    public static OrderManager Instance { get; private set; }

    [Header("Delivery Settings")]
    [SerializeField] private List<DeliveryZone> deliveryZones;

    [Header("Package Rewards")]
    [SerializeField] private int normalPoints = 100;
    [SerializeField] private int specialPoints = 250;
    [SerializeField] private int urgentPoints = 300;

    [Header("Package Time Bonuses")]
    [SerializeField] private float normalTimeBonus = 15f;
    [SerializeField] private float specialTimeBonus = 20f;
    [SerializeField] private float urgentTimeBonus = 25f;

    public DeliveryZone ActiveDeliveryZone { get; private set; }
    public PackageType ActivePackageType { get; private set; }

    public int Score { get; private set; }
    public int DeliveriesCompleted { get; private set; }

    public int LastCompletedPoints { get; private set; }
    public float LastCompletedTimeBonus { get; private set; }

    public event System.Action OnHUDUpdated;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (deliveryZones == null || deliveryZones.Count == 0)
        {
            Debug.LogError("No hay zonas de entrega asignadas.");
            return;
        }

        GenerateNewOrder();
    }

    public bool TryCompleteOrder(DeliveryZone deliveredZone)
    {
        if (ActiveDeliveryZone == null)
        {
            Debug.LogWarning("No hay ningún pedido activo.");
            return false;
        }

        if (deliveredZone != ActiveDeliveryZone)
        {
            Debug.Log("Esta no es la casa del pedido actual.");
            return false;
        }

        LastCompletedPoints = GetPointsForType(ActivePackageType);
        LastCompletedTimeBonus = GetTimeBonusForType(ActivePackageType);

        Score += LastCompletedPoints;
        DeliveriesCompleted++;

        Debug.Log(
            "¡Pedido completado! Tipo: " + ActivePackageType +
            " | Puntos: " + LastCompletedPoints
        );

        GenerateNewOrder();

        return true;
    }

    private void GenerateNewOrder()
    {
        if (deliveryZones == null || deliveryZones.Count == 0)
            return;

        List<DeliveryZone> availableZones =
            new List<DeliveryZone>();

        foreach (DeliveryZone zone in deliveryZones)
        {
            if (zone != null && zone != ActiveDeliveryZone)
                availableZones.Add(zone);
        }

        if (availableZones.Count == 0)
        {
            foreach (DeliveryZone zone in deliveryZones)
            {
                if (zone != null)
                    availableZones.Add(zone);
            }
        }

        if (availableZones.Count == 0)
            return;

        ActiveDeliveryZone =
            availableZones[Random.Range(0, availableZones.Count)];

        ActivePackageType = SelectPackageType();

        OnHUDUpdated?.Invoke();

        Debug.Log(
            "¡Nuevo pedido! Destino: " +
            ActiveDeliveryZone.gameObject.name +
            " | Paquete: " + ActivePackageType
        );
    }

    private PackageType SelectPackageType()
    {
        int roll = Random.Range(0, 100);

        if (DeliveriesCompleted < 3)
            return PackageType.Normal;

        if (DeliveriesCompleted < 6)
        {
            if (roll < 70) return PackageType.Normal;
            if (roll < 90) return PackageType.Special;
            return PackageType.Urgent;
        }

        if (DeliveriesCompleted < 10)
        {
            if (roll < 60) return PackageType.Normal;
            if (roll < 85) return PackageType.Special;
            return PackageType.Urgent;
        }

        if (roll < 50) return PackageType.Normal;
        if (roll < 80) return PackageType.Special;

        return PackageType.Urgent;
    }

    private int GetPointsForType(PackageType type)
    {
        switch (type)
        {
            case PackageType.Special:
                return specialPoints;

            case PackageType.Urgent:
                return urgentPoints;

            default:
                return normalPoints;
        }
    }

    private float GetTimeBonusForType(PackageType type)
    {
        switch (type)
        {
            case PackageType.Special:
                return specialTimeBonus;

            case PackageType.Urgent:
                return urgentTimeBonus;

            default:
                return normalTimeBonus;
        }
    }
    public void ExpireUrgentOrder()
    {
        if (ActivePackageType != PackageType.Urgent)
            return;

        Debug.Log("¡El pedido urgente ha caducado!");

        GenerateNewOrder();
    }
}
