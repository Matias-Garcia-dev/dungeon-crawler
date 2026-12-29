using Godot;

// Leads to another room when the player touches it.
// Its Entry marker is where the player appears when arriving through this door.
public partial class Door : Area2D
{
	[Signal] public delegate void PlayerEnteredEventHandler(Door door);

	[Export(PropertyHint.File, "*.tscn")] public string TargetRoom { get; set; } = "";
	[Export] public string TargetDoor { get; set; } = ""; // name of the door node in the other room

	public Vector2 EntryPosition => GetNode<Marker2D>("Entry").GlobalPosition;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player player && !player.Health.IsDead)
			EmitSignal(SignalName.PlayerEntered, this);
	}
}
