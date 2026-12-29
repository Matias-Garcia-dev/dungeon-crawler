using Godot;

// Heals the player on touch. Stays on the ground while the player is at full health.
public partial class HeartPickup : Area2D
{
	[Export] public int HealAmount { get; set; } = 2; // 2 points = one full heart

	public override void _PhysicsProcess(double delta)
	{
		// Checked every frame, so standing on it and then getting hurt also picks it up.
		foreach (Node2D body in GetOverlappingBodies())
		{
			if (body is Player player && player.Health.Heal(HealAmount))
			{
				QueueFree();
				return;
			}
		}
	}
}
