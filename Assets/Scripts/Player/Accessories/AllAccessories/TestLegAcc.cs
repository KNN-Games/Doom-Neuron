public class TestLegAcc : Accessory
{
    public override void OnEquip()
    {
        PlayerController.Instance.MoveSpeedStat.SetFlat(this, 100f);
    }
    public override void OnUnequip()
    {
        PlayerController.Instance.MoveSpeedStat.Remove(this);
    }
}