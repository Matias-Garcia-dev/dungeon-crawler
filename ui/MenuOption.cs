using Godot;

// A menu button where the mouse and the keyboard share one highlight.
public partial class MenuOption : Button
{
	public override void _Ready()
	{
		MouseEntered += () => GrabFocus();
	}
}
