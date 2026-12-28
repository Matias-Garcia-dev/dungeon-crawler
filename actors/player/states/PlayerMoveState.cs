using Godot;

public partial class PlayerMoveState : PlayerState
{
	public override void PhysicsUpdate(double delta)
	{
		if (Input.IsActionJustPressed("attack"))
		{
			Machine.TransitionTo<PlayerAttackState>();
			return;
		}

		Vector2 input = Player.GetMoveInput();
		if (input == Vector2.Zero)
		{
			Machine.TransitionTo<PlayerIdleState>();
			return;
		}

		Player.Face(input);
		Player.PlayAnimation("walk");
		Player.Velocity = input * Player.Speed;
		Player.MoveAndSlide();
	}
}
