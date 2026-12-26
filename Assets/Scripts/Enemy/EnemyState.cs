// Base class for all enemy states. T is the specific enemy type
public abstract class EnemyState
{
    public virtual void Enter() { } // Optional
    public virtual void Exit() { }  // Optional
    public abstract void Tick();    // Every state must implement this
}
public abstract class EnemyState<T> : EnemyState where T : Enemy
{
    protected readonly T enemy;
    protected EnemyState(T enemy) => this.enemy = enemy;
}
