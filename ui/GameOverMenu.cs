using Godot;

// Opens after the player dies.
public partial class GameOverMenu : OverlayMenu
{
	[Export] public Player Player { get; set; } = null!;

	public override void _Ready()
	{
		base._Ready();
		Player.Died += Open;
		GetNode<Button>("%Retry").Pressed += Restart;
		GetNode<Button>("%Quit").Pressed += QuitToTitle;
	}
}
