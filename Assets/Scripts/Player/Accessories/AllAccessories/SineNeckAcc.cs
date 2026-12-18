using UnityEngine;

/// <summary>
/// Example of an accessory with runtime state. While equipped, it changes the player's damage reduction
/// along a sine wave between +amplitude and -amplitude (negative reduction means the player takes MORE damage).
/// </summary>
/// <remarks>
/// It keeps state (elapsed, appliedValue), so every player needs their own copy of the asset.
/// AccessoryManager instantiates every accessory that enters the inventory, so this works automatically.
/// </remarks>
[CreateAssetMenu(menuName = "Accessories/Pulsing Ward")]
public class SineNeckAcc : Accessory
{
    [SerializeField] private float amplitude = 0.5f;
    [SerializeField] private float period = 4f; // Seconds for one full wave

    // Runtime state. Not serialized, so a fresh copy always starts from zero
    private float elapsed;
    private float appliedValue; // What this accessory currently adds to the player's damage reduction

    public override void OnEquip()
    {
        elapsed = 0f; // The wave starts at sin(0) = 0
        SetValue(0f);
    }

    public override void OnUnequip()
    {
        PlayerHealth.Instance.DamageReductionStat.Remove(this);
    }

    public override void Tick(float deltaTime)
    {
        elapsed += deltaTime;
        float wave = Mathf.Sin(elapsed * 2f * Mathf.PI / Mathf.Max(period, 0.01f));
        SetValue(amplitude * wave);
    }

    // ChangeDamageReduction is additive, so only the difference from the last value is sent
    private void SetValue(float newValue)
    {
        PlayerHealth.Instance.DamageReductionStat.SetFlat(this, newValue - appliedValue);
        appliedValue = newValue;
    }
}