using Godot;

// Esc opens and closes it.
public partial class PauseMenu : OverlayMenu
{
	public override void _Ready()
	{
		base._Ready();
		GetNode<Button>("%Resume").Pressed += Close;
		GetNode<Button>("%Restart").Pressed += Restart;
		GetNode<Button>("%Quit").Pressed += QuitToTitle;
	}

	public override void _Input(InputEvent @event)
	{
		if (!@event.IsActionPressed("ui_cancel"))
			return;

		if (Visible)
			Close();
		else if (!GetTree().Paused) // another menu, such as Game Over, may be open
			Open();
	}
}
