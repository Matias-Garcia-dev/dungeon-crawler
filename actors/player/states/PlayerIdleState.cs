using Godot;

public partial class PlayerIdleState : PlayerState
{
	public override void Enter()
	{
		Player.Velocity = Vector2.Zero;
		Player.PlayAnimation("idle");
	}

	public override void PhysicsUpdate(double delta)
	{
		if (Input.IsActionJustPressed("attack"))
			Machine.TransitionTo<PlayerAttackState>();
		else if (Player.GetMoveInput() != Vector2.Zero)
			Machine.TransitionTo<PlayerMoveState>();
	}
}
