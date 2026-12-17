public class TestLegAcc : Accessory
{
    public override AccessoryType Type => AccessoryType.Leg;
    public override string Name => "test_leg";

    public override void OnEquip()
    {
        PlayerHealth.Instance.ChangeDamageReduction(0.2f);
    }

    public override void OnUnequip()
    {
        PlayerHealth.Instance.ChangeDamageReduction(-0.2f);
    }
}

