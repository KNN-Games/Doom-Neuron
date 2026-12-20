using UnityEngine;

public class ShootingTest : Enemy
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private int shotDamage;
    [SerializeField] private float shotSpread;
    [SerializeField] private float shootingInterval;
    [SerializeField] private float shootingRange;
    [SerializeField] private float pathUpdateInterval = 0.2f; // Seconds between destination updates
    private float nextPathUpdateTime;
    private float nextShootTime;
    protected void Update()
    {
        if (GameManager.Instance.State != GameState.Playing) return;
        if (!agent.isOnNavMesh) return;

        if (TargetTransform == null)
        {
            SetTargetToPlayer();
        }

        // BEHAVIOUR
        if (FlatDistanceToTarget() > shootingRange)
        {
            if (Time.time < nextPathUpdateTime) return;
            nextPathUpdateTime = Time.time + pathUpdateInterval;
            MoveToTarget();
        }
        else
        {
            StopMoving();
            if (Time.time < nextShootTime) return;
            nextShootTime = Time.time + shootingInterval;
            Shoot();
        }
    }
    private void Shoot() // hitscan
    {
        Ray ray = new(firePoint.position, AimToTarget(firePoint, shotSpread));

        // QueryTriggerInteraction.Ignore: otherwise trigger volumes would stop the bullet
        if (RaycastIgnoringSelf(ray, shootingRange, out RaycastHit hit))
        {
            ApplyDamage(hit.collider, shotDamage);
        }

        Debug.DrawRay(ray.origin, ray.direction * shootingRange, Color.gray, 0.2f);
    }
}
