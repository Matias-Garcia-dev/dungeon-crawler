using Godot;

// Shows the dead pose for a moment, then restarts the scene.
public partial class PlayerDeathState : PlayerState
{
	[Export] public float RestartDelay { get; set; } = 1.5f; // seconds

	private double _timeLeft;

	public override void Enter()
	{
		_timeLeft = RestartDelay;
		Player.PlayDeadPose();
	}

	public override void PhysicsUpdate(double delta)
	{
		if (_timeLeft <= 0)
			return; // already restarting

		_timeLeft -= delta;
		if (_timeLeft <= 0)
			GetTree().ReloadCurrentScene();
	}
}
