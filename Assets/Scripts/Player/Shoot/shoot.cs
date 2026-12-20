using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
public interface ChangeWeapon
{
    void ChangeFirerate(float amount);
    void UpdateEquipment(string type, string name, string stat, int amount);
    void UpdateEquipmentName(string type, string name);
}
public class shoot : MonoBehaviour, ChangeWeapon
{
    //sound TBA
    public AudioClip shot, altshot;
    private AudioSource shotSource, altSource;

    
    //bullet
    [SerializeField] private bool useProjectileGravity = true;
    [SerializeField] private float rangeProjectileSpeed = 100f;
    [SerializeField] private float bulletLiveTime = 4;

    //hitskan
    [SerializeField] private float hitscanRage = 100f;
    [SerializeField] private LayerMask hitscanlayers;



    public int picked_weapon = 1;
    [SerializeField] private GameObject proj;


    //połączenia z innymi plikami
    public Canvas canvas;
    [SerializeField] public weapon1 weapon1;
    [SerializeField] public weapon2 weapon2;
    [SerializeField] public weapon3 weapon3;



    public void ChangeFirerate(float amount)
    {
        
    }
    public void UpdateEquipment(string type, string name, string stat, int amount)
    {
        
    }
    public void UpdateEquipmentName(string type, string name)
    {

    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + Camera.main.transform.forward* hitscanRage);
    }
// Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shotSource = gameObject.AddComponent<AudioSource>();
        altSource = gameObject.AddComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            CreateProjectile();
        }

        //zmienia aktualnie wybraną broń
        if (Keyboard.current != null && Keyboard.current.digit1Key.isPressed)
        {
            picked_weapon = 1;
        }
        if (Keyboard.current != null && Keyboard.current.digit2Key.isPressed)
        {
            picked_weapon = 2;
        }
        if (Keyboard.current != null && Keyboard.current.digit3Key.isPressed)
        {
            picked_weapon = 3;
        }
    }
    private void CreateProjectile()
    {
        GameObject bullet = Instantiate(proj, transform.position, Quaternion.identity);
        Destroy(bullet, bulletLiveTime);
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
}
