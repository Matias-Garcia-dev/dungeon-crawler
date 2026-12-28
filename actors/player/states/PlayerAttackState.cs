using Godot;

public partial class PlayerAttackState : PlayerState
{
	[Export] public float Duration { get; set; } = 0.25f; // seconds the sword stays out

	private double _timeLeft;

	public override void Enter()
	{
		_timeLeft = Duration;
		Player.Velocity = Vector2.Zero;
		Player.PlayAnimation("attack");
		Player.ShowSword();
	}

	public override void Exit()
	{
		Player.HideSword();
	}

	public override void PhysicsUpdate(double delta)
	{
		_timeLeft -= delta;
		if (_timeLeft > 0)
			return;

		if (Player.GetMoveInput() != Vector2.Zero)
			Machine.TransitionTo<PlayerMoveState>();
		else
			Machine.TransitionTo<PlayerIdleState>();
	}
}
