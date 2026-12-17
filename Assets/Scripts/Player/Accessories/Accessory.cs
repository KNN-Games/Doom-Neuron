public abstract class Accessory
{
    public abstract AccessoryType Type { get; }
    public abstract string Name { get; }

    public abstract void OnEquip();
    public abstract void OnUnequip();

    public override string ToString()
    {
        return $"{Type}: {Name}";
    }
}
