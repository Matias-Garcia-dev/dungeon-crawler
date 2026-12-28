// Base class for enemy states: gives them access to the Enemy.
public abstract partial class EnemyState : State
{
	protected Enemy Enemy => GetOwner<Enemy>();
}
