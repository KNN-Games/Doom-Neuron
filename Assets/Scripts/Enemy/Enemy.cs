using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Base class for all enemies. Handles health and navigation basics
/// </summary>
[RequireComponent(typeof(Collider))] // because of DamageZone.cs
[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour
{
    [Header("Base Enemy Stats")]
    public int Health;

    public Transform TargetTransform { get; private set; } //as in: the thing the enemy is trying to attack (player or other target)
    protected NavMeshAgent agent;
    // Targeting
    protected Vector3 TargetAimPoint => // Body center of the target, so enemies don't shoot at the feet. Works for any target
    targetCollider != null && targetCollider.enabled
        ? targetCollider.bounds.center
        : TargetTransform.position; // Fallback: transform pivot
    private Collider targetCollider;
    protected virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (Health <= 0)
        {
            Debug.LogError("Enemy health is not set. Please set the health value in the inspector.");
            Destroy(gameObject);
        }
    }
    public void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health <= 0)
        {
            Die();
        }
    }
    public void Die()
    {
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
    protected void FaceTarget()
    {
        Vector3 toTarget = TargetTransform.position - transform.position;
        toTarget.y = 0f;
        if (toTarget.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(toTarget);
        }
    }
    protected void MoveToTarget()
    {
        agent.SetDestination(TargetTransform.position);
    }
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
        float theta = Random.Range(0f, Mathf.PI * 2f); // random angle around the axis
        float z = Mathf.Cos(spreadDegree * Mathf.Deg2Rad * Random.value);
        float r = Mathf.Sqrt(1f - z * z);
        Vector3 localDir = new(r * Mathf.Cos(theta), r * Mathf.Sin(theta), z);

        // Rotate the cone so its axis points at the target instead of along startPoint's forward
        return (Quaternion.LookRotation(aimDirection) * localDir).normalized;
    }
    #endregion
}
