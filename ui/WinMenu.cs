using Godot;

// Opens after every enemy from the spawner has been killed.
public partial class WinMenu : OverlayMenu
{
	[Export] public EnemySpawner Spawner { get; set; } = null!;

	public override void _Ready()
	{
		base._Ready();
		Spawner.AllKilled += Open;
		GetNode<Button>("%PlayAgain").Pressed += Restart;
		GetNode<Button>("%Quit").Pressed += QuitToTitle;
	}
}
