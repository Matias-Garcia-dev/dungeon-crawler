using Godot;

// Holds the current room (its only child) and swaps it when the player uses a door.
public partial class RoomManager : Node2D
{
	[Signal] public delegate void RoomChangedEventHandler(Room room);

	[Export] public Player Player { get; set; } = null!;
	[Export] public CanvasItem Fade { get; set; } = null!; // black rectangle over the whole screen
	[Export] public float FadeTime { get; set; } = 0.2f;   // seconds, each way

	public Room CurrentRoom { get; private set; } = null!;

	private bool _changing;

	public override void _Ready()
	{
		SetRoom(GetChild<Room>(0));
	}

	private void SetRoom(Room room)
	{
		CurrentRoom = room;
		foreach (Door door in room.Doors)
			door.PlayerEntered += OnDoorEntered;
	}

	// Fade to black, swap the rooms, fade back in. The game is paused meanwhile.
	private void OnDoorEntered(Door door)
	{
		if (_changing)
			return;

		_changing = true;
		GetTree().Paused = true;
		string targetRoom = door.TargetRoom;
		string targetDoor = door.TargetDoor;

		Tween tween = CreateTween().SetPauseMode(Tween.TweenPauseMode.Process);
		tween.TweenProperty(Fade, "modulate:a", 1f, FadeTime);
		tween.TweenCallback(Callable.From(() => SwapRoom(targetRoom, targetDoor)));
		tween.TweenProperty(Fade, "modulate:a", 0f, FadeTime);
		tween.TweenCallback(Callable.From(OnFadeFinished));
	}

	private void SwapRoom(string roomPath, string doorName)
	{
		RemoveChild(CurrentRoom);
		CurrentRoom.QueueFree();

		var room = GD.Load<PackedScene>(roomPath).Instantiate<Room>();
		AddChild(room);
		SetRoom(room);

		Player.GlobalPosition = room.GetDoor(doorName).EntryPosition;
		EmitSignal(SignalName.RoomChanged, room);
	}

	private void OnFadeFinished()
	{
		_changing = false;
		GetTree().Paused = false;
	}
}
