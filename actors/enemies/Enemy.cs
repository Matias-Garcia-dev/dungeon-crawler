using Godot;

// Shared by all enemies. Each enemy scene sets its own sprite, speed and health.
public partial class Enemy : CharacterBody2D
{
	[Export] public float Speed = 25f; // pixels per second

	public AnimatedSprite2D Sprite { get; private set; } = null!;
	public Vector2 HomePosition { get; private set; }
	public Vector2 KnockbackDirection { get; private set; }

	private HealthComponent _health = null!;
	private HitboxComponent _touchHitbox = null!;
	private StateMachine _stateMachine = null!;

	public override void _Ready()
	{
		Sprite = GetNode<AnimatedSprite2D>("%Sprite");
		_health = GetNode<HealthComponent>("%Health");
		_touchHitbox = GetNode<HitboxComponent>("%TouchHitbox");
		_stateMachine = GetNode<StateMachine>("StateMachine");
		HomePosition = GlobalPosition;

		GetNode<HurtboxComponent>("%Hurtbox").Hurt += OnHurt;
		_stateMachine.Start();
	}

	// Plays "walk_<direction>", for example "walk_left".
	public void PlayWalk(Vector2 direction)
	{
		string facing = Mathf.Abs(direction.X) > Mathf.Abs(direction.Y)
			? (direction.X > 0 ? "right" : "left")
			: (direction.Y > 0 ? "down" : "up");

		Sprite.Play($"walk_{facing}");
	}

	private void OnHurt(HitboxComponent hitbox)
	{
		KnockbackDirection = hitbox.GlobalPosition.DirectionTo(GlobalPosition);

		if (_health.IsDead)
		{
			_touchHitbox.Active = false; // the smoke puff must not hurt
			_stateMachine.TransitionTo<EnemyDeathState>();
		}
		else
		{
			_stateMachine.TransitionTo<EnemyHurtState>();
		}
	}
}
