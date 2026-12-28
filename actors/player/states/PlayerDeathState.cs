using Godot;

// Shows the dead pose for a moment, then reports it so the game over menu can open.
public partial class PlayerDeathState : PlayerState
{
	[Export] public float Delay { get; set; } = 1.0f; // seconds

	private double _timeLeft;

	public override void Enter()
	{
		_timeLeft = Delay;
		Player.PlayDeadPose();
	}

	public override void PhysicsUpdate(double delta)
	{
		if (_timeLeft <= 0)
			return; // already reported

		_timeLeft -= delta;
		if (_timeLeft <= 0)
			Player.EmitSignal(Player.SignalName.Died);
	}
}
