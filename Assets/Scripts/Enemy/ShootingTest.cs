using UnityEngine;

/// <summary>
/// Generic shooting enemy meant so serve as template to implement enemies with states
/// </summary>
public class ShootingTest : Enemy
{
    [Header("Shooting test stats")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private int shotDamage;
    [SerializeField] private int shotHardDamage;
    [SerializeField] private float shotSpread;
    [SerializeField] private float shootingInterval;
    [SerializeField] private float shootingRange;
    private float nextShootTime;

    // States
    private readonly EnemyStateMachine stateMachine = new();
    private MovingState movingState;
    private ShootingState shootingState;

    private void Update()
    {
        if (EnemyPaused) return;
        if (TargetTransform == null && !SetTargetToPlayer()) return;

        // Created on the first active frame, when the target is already set
        if (stateMachine.Current == null)
        {
            movingState = new MovingState(this);
            shootingState = new ShootingState(this);
            stateMachine.ChangeState(movingState);
        }

        stateMachine.Tick();
    }
    // 3D distance from the fire point, so it matches the length of the hitscan ray
    private bool IsTargetShootable(float range) => FlatDistanceToTarget() < range && HasLineOfSight(firePoint);
    private void Shoot() // hitscan
    {
        Ray ray = new(firePoint.position, AimToTarget(firePoint, shotSpread));

        // QueryTriggerInteraction.Ignore: otherwise trigger volumes would stop the bullet
        if (RaycastIgnoringSelf(ray, shootingRange, out RaycastHit hit))
        {
            ApplyDamage(hit.collider, shotDamage, shotHardDamage);
        }

        Debug.DrawRay(ray.origin, ray.direction * shootingRange, Color.gray, 0.2f);
    }
    #region STATES
    private class MovingState : EnemyState<ShootingTest>
    {
        public MovingState(ShootingTest enemy) : base(enemy) { }
        public override void Tick()
        {
            // Check to change state
            if (enemy.IsTargetShootable(enemy.shootingRange * 0.8f)) // Get closer than the max range before stopping (prevents flickering)
            {
                enemy.stateMachine.ChangeState(enemy.shootingState);
                return;
            }

            // Behaviour
            enemy.MoveToTarget();
        }
    }
    private class ShootingState : EnemyState<ShootingTest>
    {
        public ShootingState(ShootingTest enemy) : base(enemy) { }
        public override void Enter()
        {
            enemy.StopMoving();
        }
        public override void Tick()
        {
            // Check to change state
            if (!enemy.IsTargetShootable(enemy.shootingRange))
            {
                enemy.stateMachine.ChangeState(enemy.movingState);
                return;
            }

            // Behaviour
            enemy.FaceTarget();
            if (Time.time < enemy.nextShootTime) return;
            enemy.nextShootTime = Time.time + enemy.shootingInterval;
            enemy.Shoot();
        }
    }
    #endregion
}
