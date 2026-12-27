using UnityEngine;
[CreateAssetMenu(fileName = "NewWeapon", menuName = "Weapons/Weapon Data")]
public class weapon1 : ScriptableObject
{
    [SerializeField] public Cooldown cooldown = new Cooldown();
    public float cool = 0.5f;
    public int damage = 20;
    public int healthcost = 10;
    public bool gravity = true;
    public float range = 4;
    public float speed = 100f;


    public bool useHitscan = false;
    public float Hitscan_range = 100f;
}
