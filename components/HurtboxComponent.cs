using Godot;

// The area that can be hit. Its collision mask decides which hitboxes hurt it.
public partial class HurtboxComponent : Area2D
{
	// Emitted after the damage has been applied to Health.
	[Signal] public delegate void HurtEventHandler(HitboxComponent hitbox);

	[Export] public HealthComponent Health { get; set; } = null!;
	[Export] public float InvincibleTime { get; set; } = 0f; // seconds of safety after a hit

	public bool IsInvincible => _invincibleLeft > 0;

	private double _invincibleLeft;

	public override void _Ready()
	{
		AreaEntered += TryHit;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!IsInvincible)
			return;

		_invincibleLeft -= delta;
		if (IsInvincible)
			return;

		// Safety just ran out: anything still touching us hits again.
		foreach (Area2D area in GetOverlappingAreas())
			TryHit(area);
	}

	private void TryHit(Area2D area)
	{
		if (area is not HitboxComponent hitbox || IsInvincible || Health.IsDead)
			return;

		Health.TakeDamage(hitbox.Damage);
		if (!Health.IsDead)
			_invincibleLeft = InvincibleTime;

		EmitSignal(SignalName.Hurt, hitbox);
	}
}
