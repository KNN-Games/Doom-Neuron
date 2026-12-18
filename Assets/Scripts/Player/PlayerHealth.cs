using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles player health, hard damage and dying
/// </summary>
/// <remarks>
/// We could easily change lose health + gain health into a single function, but I fear this might make this just more confusing.
/// Same with black bile
/// </remarks>
public class PlayerHealth : Singleton<PlayerHealth>
{
    public bool isInvulnerable = false;
    [Header("References")]
    [SerializeField] private Image bloodBar;
    [SerializeField] private Image blackBileBar;
    [Header("Base stats")]
    [field: SerializeField] public PlayerStat MaxBloodStat { get; private set; } = new(100f);
    public PlayerStat DamageReductionStat { get; } = new(); // 0 means 0%, 1 means 100% (invincibility), below 0 = extra damage.
    private int MaxBlood => MaxBloodStat.IntValue;
    private float DamageReduction => Mathf.Min(DamageReductionStat.Value, 1f);
    public int CurrentBlood { get; private set; } // this is player health/mana (that's the same thing in this game really)
    public int CurrentBlackBile { get; private set; } // alternative names: black damage, hard damage
    public bool IsDead => GameManager.Instance.State == GameState.Dead;

    protected override void Awake()
    {
        base.Awake();
        MaxBloodStat.Changed += OnMaxBloodChanged;
    }
    private void Start()
    {
        CurrentBlood = MaxBlood;
        CurrentBlackBile = 0;
        UpdateHealthBar();
    }
    #region BLOOD
    public void TakeDamage(int damage)
    {
        if (isInvulnerable || IsDead || damage <= 0) return;
        CurrentBlood -= Mathf.RoundToInt(damage * (1 - DamageReduction));
        CurrentBlood = Mathf.Max(0, CurrentBlood); // Never go negative
        UpdateHealthBar();
        if (CurrentBlood <= 0) Die();
    }
    public void RegenerateHealth(int amount)
    {
        if (amount <= 0) return;
        // Maybe we could make it so that RegenerateHealth() while dead causes Resurrect()? But that would require for death to not cause pause.
        CurrentBlood += Mathf.Clamp(amount, 0, Mathf.Max(0, MaxBlood - CurrentBlackBile - CurrentBlood));
        UpdateHealthBar();
    }
    // Runs whenever an accessory (or anything else) changes max blood
    private void OnMaxBloodChanged()
    {
        if (MaxBlood <= 0) Die();
        if (!IsDead)
        {
            // When max blood goes DOWN, current blood and bile must fit into the new max.
            // When it goes UP, current blood stays as it is: the new space is empty until the player heals.
            CurrentBlackBile = Mathf.Clamp(CurrentBlackBile, 0, MaxBlood - 1); // Leave room for 1 blood
            CurrentBlood = Mathf.Clamp(CurrentBlood, 1, MaxBlood - CurrentBlackBile);
        }
        UpdateHealthBar();
    }
    #endregion

    #region BLACK BILE
    // Hard damage/black damage/black bile. We really should decide on the name!
    public void TakeHardDamage(int damage)
    {
        if (isInvulnerable || IsDead || damage <= 0) return;
        CurrentBlackBile = Mathf.Clamp(CurrentBlackBile + damage, 0, MaxBlood); // Keep bile in valid range
        CurrentBlood = Mathf.Clamp(CurrentBlood, 0, MaxBlood - CurrentBlackBile);
        UpdateHealthBar();
        if (CurrentBlood <= 0) Die();
    }
    public void LoseHardDamage(int amount)
    {
        if (amount <= 0) return;
        CurrentBlackBile -= amount;
        CurrentBlackBile = Mathf.Clamp(CurrentBlackBile, 0, MaxBlood);
        UpdateHealthBar();
    }
    #endregion

    // Health bar
    private void UpdateHealthBar()
    {
        if (MaxBlood <= 0) return;
        bloodBar.fillAmount = CurrentBlood / (float)MaxBlood;
        blackBileBar.fillAmount = CurrentBlackBile / (float)MaxBlood;
    }
    // Death
    public void Die()
    {
        if (IsDead) return;
        GameManager.Instance.PlayerDied();
        Debug.Log("You died!");
    }
    public void Resurrect() // Resurrect and/ top of player health
    {
        if(MaxBlood <= 0)
        {
            Debug.LogWarning("MaxBlood below 0, impossible to revive");
            return;
        }
        GameManager.Instance.PlayerRevived();
        CurrentBlackBile = 0;
        CurrentBlood = MaxBlood;
        UpdateHealthBar();
    }
    public void PrintPlayerStats()
    {
        Debug.Log("Max blood: " + MaxBlood + "; Damage reduction: " + DamageReduction);
    }
}
