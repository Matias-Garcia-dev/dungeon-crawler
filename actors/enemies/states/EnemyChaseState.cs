using Godot;

// Follows the player until they get far enough away.
public partial class EnemyChaseState : EnemyState
{
	[Export] public float Speed { get; set; } = 40f;         // the player walks at 80
	[Export] public float GiveUpRadius { get; set; } = 88f;  // keep larger than the enemy's SightRadius

	private const float StopDistance = 4f; // already touching: don't jitter on top of the player

	public override void PhysicsUpdate(double delta)
	{
		if (!Enemy.IsPlayerWithin(GiveUpRadius))
		{
			// Settle here: the way back to the old home may be blocked by walls.
			Enemy.HomePosition = Enemy.GlobalPosition;
			Machine.TransitionTo<EnemyWanderState>();
			return;
		}

		Vector2 toPlayer = Enemy.Target.GlobalPosition - Enemy.GlobalPosition;
		if (toPlayer.Length() < StopDistance)
			return;

		Enemy.PlayWalk(toPlayer);
		Enemy.Velocity = toPlayer.Normalized() * Speed;
		Enemy.MoveAndSlide();
	}
}
