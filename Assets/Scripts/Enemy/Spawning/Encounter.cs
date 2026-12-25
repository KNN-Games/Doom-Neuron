using UnityEngine;
using UnityEngine.Events;


public class Encounter : MonoBehaviour
{
    [SerializeField] private UnityEvent OnEncounterBegin;
    [SerializeField] private UnityEvent OnEncounterEnd;
    private EnemySpawner[] spawners;
    private int activeEnemies = 0;
    private EncounterState currentState = EncounterState.ReadyToStart;
    private enum EncounterState { ReadyToStart, InProgress, Completed }
    private void Awake()
    {
        spawners = GetComponentsInChildren<EnemySpawner>();
        if (spawners.Length == 0)
        {
            Debug.LogWarning("Empty encounter. Add EnemySpawner components in child of Encounter object");
        }
    }
    public void StartEncounter()
    {
        if (currentState != EncounterState.ReadyToStart) return;

        currentState = EncounterState.InProgress;
        OnEncounterBegin?.Invoke();

        activeEnemies = spawners.Length;
        foreach (EnemySpawner spawner in spawners)
        {
            spawner.EnemyDied += HandleEnemyDied;
            spawner.Spawn();
        }

        Debug.Log("Start encounter");
    }
    private void EndEncounter()
    {
        currentState = EncounterState.Completed;
        OnEncounterEnd?.Invoke();
        Debug.Log("End encounter");
    }
    private void HandleEnemyDied()
    {
        activeEnemies -= 1;
        if (activeEnemies == 0) EndEncounter();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerController>(out var _)) // If player
        {
            StartEncounter();
        }
    }
    private void OnDrawGizmos()
    {
        if (TryGetComponent<BoxCollider>(out var collider))
        {
            Gizmos.color = Color.darkBlue;
            Gizmos.DrawWireCube(collider.bounds.center, collider.bounds.size);
        }
    }
}
