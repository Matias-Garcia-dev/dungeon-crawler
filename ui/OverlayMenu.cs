using Godot;

// A menu shown on top of the game. The game is paused while it is open.
// The scene's root must have Process Mode = Always so the menu still works.
public abstract partial class OverlayMenu : CanvasLayer
{
	public override void _Ready()
	{
		Visible = false;
	}

	protected void Open()
	{
		Visible = true;
		GetTree().Paused = true;
		GetNode("%Buttons").GetChild<Button>(0).GrabFocus();
	}

	protected void Close()
	{
		Visible = false;
		GetTree().Paused = false;
	}

	protected void Restart()
	{
		GetTree().Paused = false;
		GetTree().ReloadCurrentScene();
	}

	protected void QuitToTitle()
	{
		GetTree().Paused = false;
		GetTree().ChangeSceneToFile("res://ui/title_screen.tscn");
	}
}
