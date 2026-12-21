using UnityEngine;

/// <summary>
/// Simple zombie
/// </summary>
public class Stray : Enemy
{
    protected void Update()
    {
        if (EnemyPaused) return;

        // The player is created after the scene loads (see SaveManager.ApplyPendingLoad),
        // so it may not exist yet in Start(). Look for it lazily instead.
        if (TargetTransform == null)
        {
            if(!SetTargetToPlayer()) return;
        }

        MoveToTarget();
    }
}