using UnityEngine;

/// <summary>
/// Simple zombie
/// </summary>
public class Stray : Enemy
{
    [Header("Stray Stats")]
    [SerializeField] private float pathUpdateInterval = 0.2f; // Seconds between destination updates

    private float nextPathUpdateTime;

    protected void Update()
    {
        if (GameManager.Instance.State != GameState.Playing) return;
        if (!agent.isOnNavMesh) return;

        // The player is created after the scene loads (see SaveManager.ApplyPendingLoad),
        // so it may not exist yet in Start(). Look for it lazily instead.
        if (TargetTransform == null)
        {
            SetTargetToPlayer();
        }

        // Recalculating the path every frame is wasteful, a few times per second is enough
        if (Time.time < nextPathUpdateTime) return;
        nextPathUpdateTime = Time.time + pathUpdateInterval;
        MoveToTarget();
    }
}