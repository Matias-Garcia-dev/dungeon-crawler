using Godot;

// Pushes the player away from whatever hit them. No control until it ends.
public partial class PlayerHurtState : PlayerState
{
	[Export] public float Duration { get; set; } = 0.15f; // seconds
	[Export] public float KnockbackSpeed { get; set; } = 140f;

	private double _timeLeft;

	public override void Enter()
	{
		_timeLeft = Duration;
		Player.Velocity = Player.KnockbackDirection * KnockbackSpeed;
		Player.PlayAnimation("idle");
	}

	public override void PhysicsUpdate(double delta)
	{
		Player.MoveAndSlide();

		_timeLeft -= delta;
		if (_timeLeft <= 0)
			Machine.TransitionTo<PlayerIdleState>();
	}
}
