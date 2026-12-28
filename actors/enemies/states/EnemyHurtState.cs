using Godot;

// Flashes white and gets pushed away from the attacker.
public partial class EnemyHurtState : EnemyState
{
	[Export] public float Duration { get; set; } = 0.2f; // seconds
	[Export] public float KnockbackSpeed { get; set; } = 120f;

	private double _timeLeft;

	public override void Enter()
	{
		_timeLeft = Duration;
		Enemy.Velocity = Enemy.KnockbackDirection * KnockbackSpeed;
		Enemy.Sprite.Modulate = new Color(10, 10, 10); // overbright = white flash
	}

	public override void Exit()
	{
		Enemy.Sprite.Modulate = Colors.White;
	}

	public override void PhysicsUpdate(double delta)
	{
		Enemy.MoveAndSlide();

		_timeLeft -= delta;
		if (_timeLeft > 0)
			return;

		// Getting hit gives the player away, even from behind.
		if (Enemy.IsPlayerWithin(Enemy.SightRadius))
			Machine.TransitionTo<EnemyChaseState>();
		else
			Machine.TransitionTo<EnemyWanderState>();
	}
}
