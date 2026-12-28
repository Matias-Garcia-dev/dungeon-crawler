using Godot;

// The first screen of the game.
public partial class TitleScreen : Control
{
	public override void _Ready()
	{
		Button play = GetNode<Button>("%Play");
		play.Pressed += () => GetTree().ChangeSceneToFile("res://main.tscn");
		play.GrabFocus();

		GetNode<Button>("%Quit").Pressed += () => GetTree().Quit();
	}
}
