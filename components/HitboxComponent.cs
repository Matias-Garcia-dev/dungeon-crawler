using Godot;

// An area that deals damage. It only exists for the physics engine while Active is on.
public partial class HitboxComponent : Area2D
{
	[Export] public int Damage { get; set; } = 1;

	[Export]
	public bool Active
	{
		get => _active;
		set
		{
			_active = value;
			ApplyActive();
		}
	}

	private bool _active;

	public override void _Ready()
	{
		ApplyActive();
	}

	private void ApplyActive()
	{
		foreach (Node child in GetChildren())
		{
			// Deferred, because shapes can't be toggled in the middle of a physics callback.
			if (child is CollisionShape2D shape)
				shape.SetDeferred(CollisionShape2D.PropertyName.Disabled, !_active);
		}
	}
}
