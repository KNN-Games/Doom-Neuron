public class TestAccessory : Accessory
{
    public override AccessoryType Type => AccessoryType.Neck;
    public override string Name => "test_neck";

    public override void OnEquip()
    {
        PlayerHealth.Instance.ChangeDamageReduction(0.2f);
    }

    public override void OnUnequip()
    {
        PlayerHealth.Instance.ChangeDamageReduction(-0.2f);
    }
}
