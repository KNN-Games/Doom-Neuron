using UnityEngine;

public class Dummy : Enemy
{
    protected override void Start()
    {
        health = 1; // Hidden in the Inspector, set only to pass the check in Enemy.Start()
        base.Start();
    }
    public override void TakeDamage(int damage, int hardDamage = 0)
    {
        Debug.Log($"{name} damage taken: {damage}", this);
    }
}
