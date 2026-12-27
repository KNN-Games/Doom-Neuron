using UnityEngine;
using UnityEngine.InputSystem;
public class shoot : MonoBehaviour
{
    //sound TBA
    //public AudioClip shot, altshot;
    //private AudioSource shotSource, altSource;



    //basic weapon stats

    [SerializeField] public int damage = 20;
    [SerializeField] private float rangeProjectileSpeed = 100f;//bullet speed, heavly changed by bullet range 
    [SerializeField] private float bulletLiveTime = 4;//range
    [SerializeField] private bool useProjectileGravity = true;
    [SerializeField] private int healthcost = 10;

    //hitskan
    //[SerializeField] private bool useHitscan = false;
    [SerializeField] private float hitscanRage = 100f;
    [SerializeField] private LayerMask hitscanlayers;


    public int picked_weapon = 1;


    //połączenia z innymi plikami
    public Canvas canvas;
    [SerializeField] public weapon1 slot1;
    [SerializeField] public weapon1 slot2;
    [SerializeField] public weapon1 slot3;
    [SerializeField] public GameObject player;
    [SerializeField] private GameObject proj;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //shotSource = gameObject.AddComponent<AudioSource>();
        //altSource = gameObject.AddComponent<AudioSource>();
        InitWeapon(slot1);
        InitWeapon(slot2);
        InitWeapon(slot3);
    }
    private void InitWeapon(weapon1 weapon)//rozpoczyna cooldown broni przy stworzeniu jej
    {
        if (weapon == null) return;
        if (weapon.cooldown == null) weapon.cooldown = new Cooldown();
        weapon.cooldown.SetCooldown(weapon.cool);
        weapon.cooldown.StartCooldown();
    }
    // Update is called once per frame
    void Update()
    {
        //zmienia aktualnie wybraną broń
        if (Keyboard.current != null && Keyboard.current.digit1Key.isPressed) picked_weapon = 1;
        if (Keyboard.current != null && Keyboard.current.digit2Key.isPressed) picked_weapon = 2;
        if (Keyboard.current != null && Keyboard.current.digit3Key.isPressed) picked_weapon = 3;
        //Strzela
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            switch (picked_weapon)//created shoot because of redundecy
            {
                case 1:
                    Shoot(slot1);
                    break;
                case 2:
                    Shoot(slot2);
                    break;
                case 3:
                    Shoot(slot3);
                    break;
                default:
                    Debug.Log("error - you don't have this gun slot");
                    break;
            }
        }
    }
    private void Shoot(weapon1 weapon)
    {
        if (weapon.cooldown.IsCoolingDown) return;//nie strzelaj jak na cooldownie

        damage = weapon.damage;
        healthcost = weapon.healthcost;

        if (weapon.useHitscan)
        {
            hitscanRage = weapon.Hitscan_range;
            CreateHitscan();
        }
        else
        {
            useProjectileGravity = weapon.gravity;
            bulletLiveTime = weapon.range;
            rangeProjectileSpeed = weapon.speed;
            CreateProjectile();
        }

        player.GetComponent<PlayerHealth>().TakeDamage(healthcost);//zadaj sobie obrażenia

        weapon.cooldown.StartCooldown();

    }
    private void CreateProjectile()
    {
        GameObject bullet = Instantiate(proj, transform.position, Quaternion.identity);
        bullet.GetComponent<Bullet_data>().changevalue("damage",damage);
        Destroy(bullet, bulletLiveTime);//range
        //give bullet movement
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (useProjectileGravity)
        {
            rb.useGravity = true;
        }
        else
        {
            rb.useGravity = false;
        }

        rb.AddForce(Camera.main.transform.forward * rangeProjectileSpeed, ForceMode.Impulse);
    }
    private void CreateHitscan()
    {
        //TBA
    }
    private void OnDrawGizmos()//creates the hitscan line
    {
        //Gizmos.color = Color.green;
        //Gizmos.DrawLine(transform.position, transform.position + Camera.main.transform.forward * hitscanRage);
    }
}