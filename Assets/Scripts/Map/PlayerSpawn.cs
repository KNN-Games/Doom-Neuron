using UnityEngine;

/// <summary>
/// Where the player appears when entering a level without a saved position (new game, level transition).
/// Put one in every level; GameManager uses it after loading the scene. Facing direction is taken from this object's rotation.
/// </summary>
public class PlayerSpawn : MonoBehaviour
{
    public void PlacePlayer()
    {
        PlayerController.Instance.Teleport(transform.position, new Vector3(0f, transform.eulerAngles.y, 0f));
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position + Vector3.up, 0.5f);
        Gizmos.DrawRay(transform.position + Vector3.up, transform.forward);
    }
}
