using System;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Base class for all enemies. Handles health and navigation basics
/// </summary>
/// <remarks>
/// THIS REMAINS UNFINISHED UNTIL MODELS AND ANIMATIONS FOR STRAY IS READY
/// </remarks>
[RequireComponent(typeof(Collider))] // because of DamageZone.cs
[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour, IDamageable
{
    public event Action Died;
    [Header("Base Enemy Stats")]
    public int health;
    [Header("Navigation")]
    [SerializeField] private float pathUpdateInterval = 0.2f; // Seconds between destination update
    private float nextPathUpdateTime;
    public Transform TargetTransform { get; private set; } //as in: the thing the enemy is trying to attack (player or other target)
    protected NavMeshAgent agent;
    // Targeting
    protected Vector3 TargetAimPoint => // Body center of the target, so enemies don't shoot at the feet. Works for any target
    targetCollider != null && targetCollider.enabled
        ? targetCollider.bounds.center
        : TargetTransform.position; // Fallback: transform pivot

    protected bool EnemyPaused => (GameManager.Instance.State != GameState.Playing) || !agent.isOnNavMesh;
    private Collider targetCollider;
    private static readonly RaycastHit[] hitBuffer = new RaycastHit[16]; // Shared by all enemies, safe because it is filled and read within a single call (main thread only)
    protected virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (health <= 0)
        {
            Debug.LogError("Enemy health is not set. Please set the health value in the inspector.");
            Destroy(gameObject);
        }
    }
    public virtual void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }
    public void Die()
    {
        Died?.Invoke();
        Destroy(gameObject);
    }
    #region HELPER METHODS
    public void SetTarget(Transform target)
    {
        TargetTransform = target;
        // TryGetComponent sets targetCollider to null when there is no collider, which is exactly what I want
        if (target == null || !target.TryGetComponent(out targetCollider)) targetCollider = null;
    }
    protected bool SetTargetToPlayer()
    {
        if (PlayerController.Instance == null) return false;
        SetTarget(PlayerController.Instance.transform);
        return true;
    }
    // Distance ignoring height, so jumping or slopes don't break the range checks
    protected float FlatDistanceToTarget()
    {
        Vector3 toTarget = TargetTransform.position - transform.position;
        toTarget.y = 0f;
        return toTarget.magnitude;
    }
    // Turns smoothly
    protected void FaceTarget(float turnSpeed = 540f) // degrees per second
    {
        Vector3 toTarget = TargetTransform.position - transform.position;
        toTarget.y = 0f;
        if (toTarget.sqrMagnitude < 0.0001f) return;

        Quaternion look = Quaternion.LookRotation(toTarget);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, look, turnSpeed * Time.deltaTime);
    }

    protected void MoveToTarget()
    {
        if (Time.time < nextPathUpdateTime) return;
        nextPathUpdateTime = Time.time + pathUpdateInterval;
        agent.SetDestination(TargetTransform.position);
    }
    protected void StopMoving()
    {
        if (agent.hasPath) agent.ResetPath();
        agent.velocity = Vector3.zero;
    }
    protected void ApplyDamage(Collider hitCollider, int damage, int hardDamage = 0)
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
    protected bool HasLineOfSight(Transform startPoint)
    {
        Vector3 toTarget = TargetAimPoint - startPoint.position;
        int count = Physics.RaycastNonAlloc(startPoint.position, toTarget.normalized, hitBuffer,
            toTarget.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            Collider hit = hitBuffer[i].collider;
            if (hit.transform.IsChildOf(TargetTransform)) continue;
            if (hit.GetComponentInParent<Enemy>() != null) continue; // Includes self
            return false; // Something else is in the way
        }
        return true;
    }
    #endregion

    #region SHOOTING
    /// <summary>
    /// Returns a normalized direction from startPoint towards the target.
    /// spreadDegree is the half-angle of a cone around the perfect aim direction, 0 means a perfect shot.
    /// </summary>
    protected Vector3 AimToTarget(Transform startPoint, float spreadDegree = 0f)
    {
        Vector3 toTarget = TargetAimPoint - startPoint.position;
        if (toTarget.sqrMagnitude < 0.0001f) return startPoint.forward; // Target is on top of enemy, any direction will do
        Vector3 aimDirection = toTarget.normalized;

        if (spreadDegree <= 0f) return aimDirection;

        // Random direction inside a cone around the local +Z axis
        float theta = UnityEngine.Random.Range(0f, Mathf.PI * 2f); // random angle around the axis
        float z = Mathf.Cos(spreadDegree * Mathf.Deg2Rad * UnityEngine.Random.value);
        float r = Mathf.Sqrt(1f - z * z);
        Vector3 localDir = new(r * Mathf.Cos(theta), r * Mathf.Sin(theta), z);

        // Rotate the cone so its axis points at the target instead of along startPoint's forward
        return (Quaternion.LookRotation(aimDirection) * localDir).normalized;
    }
    /// <summary>
    /// Use this to ignore self on hitscan shots
    /// </summary>
    protected bool RaycastIgnoringSelf(Ray ray, float distance, out RaycastHit closest)
    {
        // RaycastNonAlloc returns hits in no particular order, so we pick the closest one ourselves
        int count = Physics.RaycastNonAlloc(ray, hitBuffer, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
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
    #endregion
}
