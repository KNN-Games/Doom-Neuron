using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Modifiable stat that can be changed by percent (miltiplication) or flat (addition)
/// </summary>
/// <remarks>
/// The same object cannot apply the same effect twice.
/// Percent items are written as fractions: 0.2 means +20%, -0.3 means -30%. Two +20% items give +40%, not +44%.
/// Use the object that applies the effect as the source (usually "this").
/// Always call Remove() with the same source when the effect ends.
/// </remarks>
[Serializable] // Unity shows the base value in the Inspector wherever a PlayerStat field is serialized
public class PlayerStat
{
    [SerializeField] private float baseValue = 0f;
    [SerializeField] private float minValue = -Mathf.Infinity;
    [SerializeField] private float maxValue = Mathf.Infinity;
    /// <summary>
    /// Invoked after an item was added, changed or removed (not when the same value is set again).
    /// Subscribe to it when something has to react to the new result, e.g. PlayerHealth for max blood.
    /// </summary>
    public event Action Changed;

    private readonly Dictionary<object, float> flat = new();
    private readonly Dictionary<object, float> percent = new();

    public float Value => Mathf.Clamp((baseValue + Sum(flat)) * (1f + Sum(percent)), minValue, maxValue);
    public int IntValue => Mathf.RoundToInt(Value); // For whole-number stats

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