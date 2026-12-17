public class TestFingerAcc : Accessory
{
    public override AccessoryType Type => AccessoryType.Finger;
    public override string Name => "test_finger";

    public override void OnEquip()
    {
        PlayerHealth.Instance.ChangeDamageReduction(0.2f);
    }

    public override void OnUnequip()
    {
        PlayerHealth.Instance.ChangeDamageReduction(-0.2f);
    }
}
