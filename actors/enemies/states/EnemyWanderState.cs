using Godot;

// Walks a little, rests a little, and stays near where it was placed.
public partial class EnemyWanderState : EnemyState
{
	[Export] public float Radius { get; set; } = 32f;     // how far from home it may wander
	[Export] public float WalkTime { get; set; } = 1.0f;  // seconds
	[Export] public float RestTime { get; set; } = 0.8f;  // seconds

	private static readonly Vector2[] Directions =
		{ Vector2.Up, Vector2.Down, Vector2.Left, Vector2.Right };

	private Vector2 _direction;
	private double _timeLeft;

	public override void Enter()
	{
		Rest();
	}

	public override void PhysicsUpdate(double delta)
	{
		if (Enemy.CanSeePlayer())
		{
			Machine.TransitionTo<EnemyAlertState>();
			return;
		}

		_timeLeft -= delta;
		if (_timeLeft <= 0)
		{
			if (_direction == Vector2.Zero)
				Walk();
			else
				Rest();
		}

		Enemy.Velocity = _direction * Enemy.Speed;
		Enemy.MoveAndSlide();

		// Barely moving while trying to walk means there is a wall in the way.
		bool walking = _direction != Vector2.Zero;
		if (walking && Enemy.GetRealVelocity().Length() < Enemy.Speed * 0.5f)
			Rest();
	}

	private void Rest()
	{
		_direction = Vector2.Zero;
		_timeLeft = RestTime;
	}

	private void Walk()
	{
		_direction = Directions[GD.Randi() % Directions.Length];

		// If this walk would end too far from home, head back home instead.
		Vector2 destination = Enemy.GlobalPosition + _direction * Enemy.Speed * WalkTime;
		if (destination.DistanceTo(Enemy.HomePosition) > Radius)
			_direction = Enemy.GlobalPosition.DirectionTo(Enemy.HomePosition);

		_timeLeft = WalkTime;
		Enemy.PlayWalk(_direction);
	}
}
