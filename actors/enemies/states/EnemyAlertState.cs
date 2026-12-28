using Godot;

// The enemy just spotted the player: stands still with a "!" for a moment, then chases.
public partial class EnemyAlertState : EnemyState
{
	[Export] public float Duration { get; set; } = 0.4f; // seconds

	private double _timeLeft;

	public override void Enter()
	{
		_timeLeft = Duration;
		Enemy.PlayWalk(Enemy.GlobalPosition.DirectionTo(Enemy.Target.GlobalPosition));
		Enemy.AlertIcon.Visible = true;
	}

	public override void Exit()
	{
		Enemy.AlertIcon.Visible = false;
	}

	public override void PhysicsUpdate(double delta)
	{
		_timeLeft -= delta;
		if (_timeLeft <= 0)
			Machine.TransitionTo<EnemyChaseState>();
	}
}
