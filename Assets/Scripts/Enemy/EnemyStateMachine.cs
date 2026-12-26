public class EnemyStateMachine
{
    public EnemyState Current { get; private set; }

    public void ChangeState(EnemyState newState)
    {
        if (newState == Current) return;
        Current?.Exit();
        Current = newState;
        Current.Enter();
    }

    public void Tick() => Current?.Tick();
}