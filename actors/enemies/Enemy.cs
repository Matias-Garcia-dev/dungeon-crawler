using Godot;

// Shared by all enemies. Each enemy scene sets its own sprite, speed and health.
public partial class Enemy : CharacterBody2D
{
	[Signal] public delegate void DiedEventHandler();

	[Export] public float Speed = 25f; // pixels per second

	[Export] public float SightRadius = 0f; // pixels; 0 = never chases the player
	[Export(PropertyHint.Range, "0,360,5,degrees")] public float SightAngle = 90f; // full width of the vision cone
	[Export] public bool ShowSightCone = false; // for testing: draws the cone during play

	[Export] public PackedScene Drop; // item left behind on death; empty = nothing
	[Export(PropertyHint.Range, "0,1,0.05")] public float DropChance = 0.5f;

	public AnimatedSprite2D Sprite { get; private set; } = null!;
	public Sprite2D AlertIcon { get; private set; } = null!;
	public Vector2 Facing { get; private set; } = Vector2.Down; // where the sprite looks
	public Player Target { get; private set; }
	public Vector2 HomePosition { get; set; } // it wanders around this point
	public Vector2 KnockbackDirection { get; private set; }

	private HealthComponent _health = null!;
	private HitboxComponent _touchHitbox = null!;
	private StateMachine _stateMachine = null!;

	public override void _Ready()
	{
		Sprite = GetNode<AnimatedSprite2D>("%Sprite");
		AlertIcon = GetNode<Sprite2D>("%AlertIcon");
		_health = GetNode<HealthComponent>("%Health");
		_touchHitbox = GetNode<HitboxComponent>("%TouchHitbox");
		_stateMachine = GetNode<StateMachine>("StateMachine");
		HomePosition = GlobalPosition;

		GetNode<HurtboxComponent>("%Hurtbox").Hurt += OnHurt;
		_stateMachine.Start();
	}

	// True if the player is inside the vision cone in front of the sprite.
	public bool CanSeePlayer()
	{
		if (!IsPlayerWithin(SightRadius))
			return false;

		Vector2 toPlayer = Target.GlobalPosition - GlobalPosition;
		return Mathf.Abs(Facing.AngleTo(toPlayer)) <= Mathf.DegToRad(SightAngle) / 2f;
	}

	// True if the player is alive and at most this many pixels away.
	public bool IsPlayerWithin(float radius)
	{
		Target ??= GetTree().GetFirstNodeInGroup("player") as Player;

		return Target != null
			&& !Target.Health.IsDead
			&& GlobalPosition.DistanceTo(Target.GlobalPosition) <= radius;
	}

	// Turns to the closest of the four directions and plays "walk_left", "walk_up"...
	public void PlayWalk(Vector2 direction)
	{
		(string name, Facing) = Mathf.Abs(direction.X) > Mathf.Abs(direction.Y)
			? (direction.X > 0 ? ("right", Vector2.Right) : ("left", Vector2.Left))
			: (direction.Y > 0 ? ("down", Vector2.Down) : ("up", Vector2.Up));

		Sprite.Play($"walk_{name}");
		QueueRedraw();
	}

	// Shows the vision cone when ShowSightCone or Debug > Visible Collision Shapes is on.
	public override void _Draw()
	{
		if (SightRadius <= 0 || !(ShowSightCone || GetTree().DebugCollisionsHint))
			return;

		const int Steps = 16;
		var points = new Vector2[Steps + 2]; // points[0] stays at the enemy's center
		float width = Mathf.DegToRad(SightAngle);
		for (int i = 0; i <= Steps; i++)
			points[i + 1] = Facing.Rotated(-width / 2f + width * i / Steps) * SightRadius;

		DrawColoredPolygon(points, new Color(1, 0, 0, 0.45f));
	}

	public void TryDropItem()
	{
		if (Drop == null || GD.Randf() >= DropChance)
			return;

		var item = Drop.Instantiate<Node2D>();
		item.Position = Position;
		AddSibling(item);
	}

	private void OnHurt(HitboxComponent hitbox)
	{
		KnockbackDirection = hitbox.GlobalPosition.DirectionTo(GlobalPosition);

		if (_health.IsDead)
		{
			_touchHitbox.Active = false; // the smoke puff must not hurt
			_stateMachine.TransitionTo<EnemyDeathState>();
			EmitSignal(SignalName.Died);
		}
		else
		{
			_stateMachine.TransitionTo<EnemyHurtState>();
		}
	}
}
