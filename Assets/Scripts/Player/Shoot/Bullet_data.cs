using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "Bullet_data", menuName = "Scriptable Objects/Bullet_data")]
public class Bullet_data : MonoBehaviour
{
    public LayerMask layersToHit;
    private Vector3 screenPosition;
    private Vector3 worldPosition;
    //bullet stats
    [SerializeField] public int damage = 20;
    //custom bullet effects go here

    public void changevalue(string value,int amount)
    {
        switch (value)
        {
            case "damage":
                damage = amount;
                break;
            //daj tutaj zmiany innych wartości
            default:
                Debug.Log("error - that value does not exist");
                break;
        }
    }
    //old Script to fix
    void Start()
    {
        screenPosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hitdata, 100, layersToHit))
        {
            worldPosition = hitdata.point;
            Vector3 direction = worldPosition - transform.position;
            direction.y = 0;
            float angle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, angle, 0);
        }
    }
    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.GetComponent<Enemy>() != null)
    //    {
    //        other.GetComponent<Enemy>().TakeDamage(damage);
    //    }
    //    Destroy(gameObject);
    //}
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<Enemy>() != null)
        {
            collision.gameObject.GetComponent<Enemy>().TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}
