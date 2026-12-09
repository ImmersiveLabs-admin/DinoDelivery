using UnityEngine;

public class DeliveryTargetMarker : MonoBehaviour
{
    [Header("Floating Animation")]
    [SerializeField] private float floatHeight = 0.35f;
    [SerializeField] private float floatSpeed = 2f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.localPosition;
    }

    private void Update()
    {
        float offset = Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        transform.localPosition = startPosition +
            Vector3.up * offset;
    }
}