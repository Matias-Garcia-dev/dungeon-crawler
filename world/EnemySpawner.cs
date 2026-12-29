using Godot;

// Spawns enemies one at a time: when one dies, the next appears after a short delay.
// The current room's SpawnPoints are the possible places. The one farthest from the player is used.
// Kills are counted across all rooms.
public partial class EnemySpawner : Node2D
{
	[Signal] public delegate void KillsChangedEventHandler(int kills, int total);
	[Signal] public delegate void AllKilledEventHandler();

	[Export] public PackedScene EnemyScene { get; set; } = null!;
	[Export] public Player Player { get; set; } = null!;
	[Export] public RoomManager Rooms { get; set; } = null!;
	[Export] public int Total { get; set; } = 3; // kills needed to win

	public int Kills { get; private set; }

	private Timer _delay = null!;

	public override void _Ready()
	{
		_delay = GetNode<Timer>("Delay");
		_delay.Timeout += OnDelayFinished;
		Rooms.RoomChanged += OnRoomChanged;
		Spawn();
	}

	// Enemies and dropped items stay behind with the old room. A new enemy waits in the new one.
	private void OnRoomChanged(Room room)
	{
		foreach (Node child in GetChildren())
		{
			if (child != _delay)
				child.QueueFree();
		}

		if (Kills >= Total)
			return; // already won: the delay is about to open the win screen

		_delay.Stop();
		Spawn();
	}

	private void Spawn()
	{
		var enemy = EnemyScene.Instantiate<Enemy>();
		enemy.Position = FarthestSpawnPoint();
		enemy.Died += OnEnemyDied;
		AddChild(enemy);
	}

	private void OnEnemyDied()
	{
		Kills++;
		EmitSignal(SignalName.KillsChanged, Kills, Total);
		_delay.Start();
	}

	private void OnDelayFinished()
	{
		if (Player.Health.IsDead)
			return;

		if (Kills >= Total)
			EmitSignal(SignalName.AllKilled);
		else
			Spawn();
	}

	private Vector2 FarthestSpawnPoint()
	{
		Vector2 best = Vector2.Zero;
		float bestDistance = -1f;

		foreach (Marker2D marker in Rooms.CurrentRoom.SpawnPoints)
		{
			float distance = marker.GlobalPosition.DistanceTo(Player.GlobalPosition);
			if (distance > bestDistance)
			{
				best = marker.GlobalPosition;
				bestDistance = distance;
			}
		}

		return best;
	}
}
