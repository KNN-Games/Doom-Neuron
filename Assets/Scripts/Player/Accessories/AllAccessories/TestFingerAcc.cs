using UnityEngine;

[CreateAssetMenu(menuName = "Accessories/Test Finger")]
public class TestFingerAcc : Accessory
{
    public override void OnEquip()
    {
        PlayerHealth.Instance.DamageReductionStat.SetFlat(this, 0.2f);
    }
    public override void OnUnequip()
    {
        PlayerHealth.Instance.DamageReductionStat.Remove(this);
    }
}