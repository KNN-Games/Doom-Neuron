using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Modifiable stat that can be changed by percent (miltiplication) or flat (addition)
/// </summary>
/// <remarks>
/// Result = (base + sum of flat items) * (1 + sum of percent items)
/// The same object cannot apply the same effect twice.
/// Percent items are written as fractions: 0.2 means +20%, -0.3 means -30%. Two +20% items give +40%, not +44%.
/// Use the object that applies the effect as the source (usually "this").
/// Always call Remove() with the same source when the effect ends.
/// Limits (like keeping speed above 0) belong where the result is used, not here.
/// </remarks>
[Serializable] // Unity shows the base value in the Inspector wherever a PlayerStat field is serialized
public class PlayerStat
{
    [SerializeField] private float baseValue;
    /// <summary>
    /// Invoked after an item was added, changed or removed (not when the same value is set again).
    /// Subscribe to it when something has to react to the new result, e.g. PlayerHealth for max blood.
    /// </summary>
    public event Action Changed;

    public PlayerStat() { } // Required: Unity uses it when loading, so the dictionaries above get created
    public PlayerStat(float baseValue) { this.baseValue = baseValue; }

    private readonly Dictionary<object, float> flat = new();
    private readonly Dictionary<object, float> percent = new();

    public float Value => (baseValue + Sum(flat)) * (1f + Sum(percent));
    public int IntValue => Mathf.RoundToInt(Value); // For whole-number stats like max blood

    /// <summary>
    /// Final value of the stat for the given base value. Use 0 as the base for stats that have no base (like damage reduction).
    /// </summary>
    public float Calculate(float baseValue)
    {
        return (baseValue + Sum(flat)) * (1f + Sum(percent));
    }

    /// <summary>
    /// Sets the flat bonus of the given source (e.g. +2 speed). Replaces the previous flat value from the same source.
    /// </summary>
    public void SetFlat(object source, float value)
    {
        if (flat.TryGetValue(source, out float old) && old == value) return; // Exact comparison is intended: same value set again
        flat[source] = value;
        Changed?.Invoke();
    }

    /// <summary>
    /// Sets the percent bonus of the given source (0.2 = +20%). Replaces the previous percent value from the same source.
    /// </summary>
    public void SetPercent(object source, float value)
    {
        if (percent.TryGetValue(source, out float old) && old == value) return;
        percent[source] = value;
        Changed?.Invoke();
    }

    /// <summary>
    /// Removes both the flat and the percent item of the given source. Does nothing if the source has none.
    /// </summary>
    public void Remove(object source)
    {
        bool removed = flat.Remove(source);
        removed |= percent.Remove(source); // |= (not ||) so both dictionaries are always cleaned
        if (removed) Changed?.Invoke();
    }

    private static float Sum(Dictionary<object, float> items)
    {
        float sum = 0f;
        foreach (float value in items.Values) sum += value;
        return sum;
    }
}