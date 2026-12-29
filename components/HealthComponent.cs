using Godot;

// Keeps track of hit points. Works for the player, enemies, breakable pots...
public partial class HealthComponent : Node
{
	[Signal] public delegate void HealthChangedEventHandler(int current, int max);

	[Export] public int MaxHealth { get; set; } = 3;

	public int Current { get; private set; }
	public bool IsDead => Current <= 0;

	public override void _Ready()
	{
		Current = MaxHealth;
	}

	public void TakeDamage(int amount)
	{
		if (IsDead)
			return;

		Current = Mathf.Max(Current - amount, 0);
		EmitSignal(SignalName.HealthChanged, Current, MaxHealth);
	}

	// Returns false if there was nothing to heal.
	public bool Heal(int amount)
	{
		if (IsDead || Current >= MaxHealth)
			return false;

		Current = Mathf.Min(Current + amount, MaxHealth);
		EmitSignal(SignalName.HealthChanged, Current, MaxHealth);
		return true;
	}
}
