using System;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy enemyPrefab;
    public event Action EnemyDied;
    private Enemy spawnedEnemy;

    public void Spawn()
    {
        if (spawnedEnemy != null) Destroy(spawnedEnemy.gameObject);

        spawnedEnemy = Instantiate(enemyPrefab, transform.position, transform.rotation);
        spawnedEnemy.Died += () => EnemyDied?.Invoke();
    }
    private void OnDrawGizmos()
    {
        if (enemyPrefab == null || !enemyPrefab.TryGetComponent(out Collider col)) return;

        Gizmos.color = Color.red;
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, enemyPrefab.transform.localScale);

        switch (col)
        {
            case BoxCollider box:
                Gizmos.DrawWireCube(box.center, box.size);
                break;

            case SphereCollider sphere:
                Gizmos.DrawWireSphere(sphere.center, sphere.radius);
                break;

            case MeshCollider mesh when mesh.sharedMesh != null:
                Gizmos.DrawWireMesh(mesh.sharedMesh);
                break;

            case CapsuleCollider capsule:
                Vector3 size = Vector3.one * (capsule.radius * 2f);
                size[capsule.direction] = capsule.height; // 0 = X, 1 = Y, 2 = Z
                Gizmos.DrawWireCube(capsule.center, size);
                break;
        }

        Gizmos.matrix = Matrix4x4.identity;
    }
}