using UnityEngine;

[CreateAssetMenu(menuName = "Accessories/Test Leg")]
public class TestLegAcc : Accessory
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