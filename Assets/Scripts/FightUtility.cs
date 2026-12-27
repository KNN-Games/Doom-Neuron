using UnityEngine;

public static class FightUtility
{
    private const float MaxHitscanRange = 500f;
    private static readonly RaycastHit[] hitBuffer = new RaycastHit[64];

    public static void ApplyDamage(Collider hitCollider, int damage, int hardDamage = 0)
    {
        // GetComponentInParent also finds the component when the collider is on a child
        IDamageable target = hitCollider.GetComponentInParent<IDamageable>();
        target?.TakeDamage(damage, hardDamage);
    }

    public static void Hitscan(Transform shooter, Vector3 origin, Vector3 direction, 
        int damage, int hardDamage = 0, float spreadDegree = 0f)
    {
        Ray ray = new(origin, ApplySpread(direction, spreadDegree));
        float distance = MaxHitscanRange;

        if (RaycastIgnoringSelf(ray, shooter, out RaycastHit hit))
        {
            distance = hit.distance;
            ApplyDamage(hit.collider, damage, hardDamage);
        }

        Debug.DrawRay(ray.origin, ray.direction * distance, Color.gray, 0.2f);
    }

    // Returns a random direction inside a cone; spreadDegree is the half-angle
    private static Vector3 ApplySpread(Vector3 direction, float spreadDegree)
    {
        if (direction.sqrMagnitude < 0.0001f) return Vector3.forward; // Direction is irrelevant
        direction.Normalize();
        if (spreadDegree <= 0f) return direction;

        // Build the cone around the +Z axis. Shots are denser near the center
        float theta = Random.Range(0f, Mathf.PI * 2f);
        float z = Mathf.Cos(spreadDegree * Mathf.Deg2Rad * Random.value);
        float r = Mathf.Sqrt(1f - z * z);
        Vector3 localDirection = new(r * Mathf.Cos(theta), r * Mathf.Sin(theta), z);

        // Rotate the cone so its axis matches the aim direction
        return Quaternion.LookRotation(direction) * localDirection;
    }

    private static bool RaycastIgnoringSelf(Ray ray, Transform shooter, out RaycastHit closest)
    {
        // RaycastNonAlloc returns hits in no particular order, so we pick the closest one ourselves.
        // Triggers are ignored, otherwise trigger volumes would stop the bullet
        int count = Physics.RaycastNonAlloc(ray, hitBuffer, MaxHitscanRange,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        closest = default;
        bool found = false;

        for (int i = 0; i < count; i++)
        {
            RaycastHit candidate = hitBuffer[i];
            if (candidate.collider.transform.IsChildOf(shooter)) continue; // Our own collider
            if (found && candidate.distance >= closest.distance) continue;

            closest = candidate;
            found = true;
        }
        return found;
    }
}