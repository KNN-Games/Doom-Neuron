using UnityEngine;

public static class FightUtility
{
    private static readonly RaycastHit[] hitBuffer = new RaycastHit[16];
    public static void ApplyDamage(Collider hitCollider, int damage, int hardDamage = 0)
    {
        // GetComponentInParent also finds the component when the collider is on a child
        IDamageable target = hitCollider.GetComponentInParent<IDamageable>();
        if (target == null) return; // Nothing found

        target.TakeDamage(damage);
        if (target is PlayerHealth playerHealth)
        {
            playerHealth.TakeHardDamage(hardDamage);
        }
    }
    public static void Hitscan(Transform firePoint, Vector3 target, int damage, int hardDamage = 0, float spreadDegree = 0f)
    {
        Transform parentObject = firePoint.gameObject.GetComponentInParent<Transform>();
        Ray ray = new(firePoint.position, AimToTarget(firePoint.position, target, spreadDegree));

        // QueryTriggerInteraction.Ignore: otherwise trigger volumes would stop the bullet
        if (RaycastIgnoringSelf(ray, parentObject, out RaycastHit hit))
        {
            ApplyDamage(hit.collider, damage, hardDamage);
        }

        Debug.DrawRay(ray.origin, ray.direction * 500, Color.gray, 0.2f);
    }

    private static Vector3 AimToTarget(Vector3 start, Vector3 target, float spreadDegree = 0f)
    {
        Vector3 toTarget = target - start;
        if (toTarget.sqrMagnitude < 0.0001f) return Vector3.forward; // start and target is extremely close, direction is irrelevant
        Vector3 aimDirection = toTarget.normalized;

        if (spreadDegree <= 0f) return aimDirection;

        // Random direction inside a cone around the local +Z axis
        float theta = Random.Range(0f, Mathf.PI * 2f); // random angle around the axis
        float z = Mathf.Cos(spreadDegree * Mathf.Deg2Rad * Random.value);
        float r = Mathf.Sqrt(1f - z * z);
        Vector3 localDir = new(r * Mathf.Cos(theta), r * Mathf.Sin(theta), z);

        // Rotate the cone so its axis points at the target instead of along startPoint's forward
        return (Quaternion.LookRotation(aimDirection) * localDir).normalized;
    }
    private static bool RaycastIgnoringSelf(Ray ray, Transform transform, out RaycastHit closest)
    {
        // RaycastNonAlloc returns hits in no particular order, so we pick the closest one ourselves
        int count = Physics.RaycastNonAlloc(ray, hitBuffer, 500, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        closest = default;
        bool found = false;

        for (int i = 0; i < count; i++)
        {
            RaycastHit candidate = hitBuffer[i];
            if (candidate.collider.transform.IsChildOf(transform)) continue; // Our own collider
            if (found && candidate.distance >= closest.distance) continue;

            closest = candidate;
            found = true;
        }
        return found;
    }
}
