using UnityEngine;

public class PackageLandingMarker : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float groundOffset = 0.05f;

    private PackageController packageController;

    private void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        // Desaparecer cuando el paquete aterrice.
        if (packageController != null && packageController.HasLanded)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 position = target.position;
        position.y = groundOffset;

        transform.position = position;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;

        if (target != null)
        {
            packageController = target.GetComponent<PackageController>();
        }
    }
}