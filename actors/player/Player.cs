using Godot;

// Holds the player's data and helpers. What it does each frame is decided by its states.
public partial class Player : CharacterBody2D
{
	// Emitted once the dead pose has been shown for a moment.
	[Signal] public delegate void DiedEventHandler();

	[Export] public float Speed = 80f; // pixels per second (screen is 320 wide)

	public HealthComponent Health { get; private set; } = null!;
	public Vector2 KnockbackDirection { get; private set; }

	private AnimatedSprite2D _sprite = null!;
	private HurtboxComponent _hurtbox = null!;
	private StateMachine _stateMachine = null!;
	private Node2D _swordPivot = null!;
	private HitboxComponent _swordHitbox = null!;
	private string _facing = "down";

	public override void _Ready()
	{
		_sprite = GetNode<AnimatedSprite2D>("%Sprite");
		_swordPivot = GetNode<Node2D>("%SwordPivot");
		_swordHitbox = GetNode<HitboxComponent>("%SwordHitbox");

		Health = GetNode<HealthComponent>("%Health");
		_hurtbox = GetNode<HurtboxComponent>("%Hurtbox");
		_stateMachine = GetNode<StateMachine>("StateMachine");

		_hurtbox.Hurt += OnHurt;
		HideSword();
		_stateMachine.Start();
	}

	public override void _Process(double delta)
	{
		// Blink while invincible: 50 ms hidden, 50 ms visible.
		_sprite.Visible = !_hurtbox.IsInvincible || Time.GetTicksMsec() / 50 % 2 == 0;
	}

	public Vector2 GetMoveInput()
	{
		return Input.GetVector("move_left", "move_right", "move_up", "move_down");
	}

	public void Face(Vector2 direction)
	{
		_facing = Mathf.Abs(direction.X) > Mathf.Abs(direction.Y)
			? (direction.X > 0 ? "right" : "left")
			: (direction.Y > 0 ? "down" : "up");
	}

	// Plays "<action>_<facing>", for example "walk_left".
	public void PlayAnimation(string action)
	{
		string anim = $"{action}_{_facing}";

		if (_sprite.Animation != anim && _sprite.SpriteFrames.HasAnimation(anim))
			_sprite.Play(anim);
	}

	public void PlayDeadPose()
	{
		_sprite.Play("dead");
	}

	public void ShowSword()
	{
		// The sword points right at 0 degrees. The offsets line it up with the hand in each pose.
		(_swordPivot.RotationDegrees, _swordPivot.Position) = _facing switch
		{
			"right" => (0f, new Vector2(0, 4)),
			"left" => (180f, new Vector2(0, 4)),
			"up" => (-90f, new Vector2(-3, 0)),
			_ => (90f, new Vector2(-2, 0)),
		};

		_swordPivot.Visible = true;
		_swordHitbox.Active = true;
	}

	public void HideSword()
	{
		_swordPivot.Visible = false;
		_swordHitbox.Active = false;
	}

	private void OnHurt(HitboxComponent hitbox)
	{
		KnockbackDirection = hitbox.GlobalPosition.DirectionTo(GlobalPosition);

		if (Health.IsDead)
			_stateMachine.TransitionTo<PlayerDeathState>();
		else
			_stateMachine.TransitionTo<PlayerHurtState>();
	}
}
