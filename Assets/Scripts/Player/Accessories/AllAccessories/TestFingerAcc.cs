using UnityEngine;

[CreateAssetMenu(menuName = "Accessories/Test Finger")]
public class TestFingerAcc : Accessory
{
    public override void OnEquip()
    {
        PlayerHealth.Instance.ChangeDamageReduction(0.2f);
    }
    public override void OnUnequip()
    {
        PlayerHealth.Instance.ChangeDamageReduction(-0.2f);
    }
}