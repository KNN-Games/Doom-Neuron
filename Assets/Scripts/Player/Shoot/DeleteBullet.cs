using UnityEngine;
using UnityEngine.InputSystem;

public class DeleteBullet : MonoBehaviour
{
    public LayerMask layersToHit;
    private Vector3 screenPosition;
    private Vector3 worldPosition;
    //old to be fixed
    void Start()
    {
        screenPosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);

        if(Physics.Raycast(ray, out RaycastHit hitdata, 100, layersToHit))
        {
            worldPosition = hitdata.point;
            Vector3 direction = worldPosition - transform.position;
            direction.y = 0;
            float angle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, angle, 0);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }

}
