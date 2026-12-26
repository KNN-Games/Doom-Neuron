using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Deals damage to player and enemies in an interval
/// </summary>
[RequireComponent(typeof(Collider))]
public class DamageZone : MonoBehaviour
{
    [SerializeField] private int damage;
    [SerializeField] private int hardDamage;
    [SerializeField] private float interval = 1f;
    private readonly Dictionary<Collider, float> nextDamageTime = new();

    private void OnTriggerStay(Collider other)
    {
        IDamageable target = other.GetComponentInParent<IDamageable>();
        if (target == null) return; // Nothing found

        if (!nextDamageTime.ContainsKey(other)) // Add to dictionary if not already in it
        {
            nextDamageTime[other] = Time.time;
        }

        if (Time.time < nextDamageTime[other]) return; // If not yet time to damage

        target.TakeDamage(damage);
        if (target is PlayerHealth playerHealth)
        {
            playerHealth.TakeHardDamage(hardDamage);
        }

        nextDamageTime[other] = Time.time + interval;
    }
    private void OnTriggerExit(Collider other)
    {
        // Reset so leaving and re-entering starts a fresh tick cycle
        nextDamageTime.Remove(other);
    }
}
