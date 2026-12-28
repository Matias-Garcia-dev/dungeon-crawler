using Godot;

// Runs exactly one child State at a time.
public partial class StateMachine : Node
{
	[Export] public State InitialState { get; set; } = null!;

	public State Current { get; private set; }

	// The owner calls this from its own _Ready, once its node references are set.
	public void Start()
	{
		foreach (Node child in GetChildren())
		{
			if (child is State state)
				state.Machine = this;
		}

		ChangeTo(InitialState);
	}

	public override void _PhysicsProcess(double delta)
	{
		Current?.PhysicsUpdate(delta);
	}

	public void TransitionTo<T>() where T : State
	{
		foreach (Node child in GetChildren())
		{
			if (child is T next)
			{
				ChangeTo(next);
				return;
			}
		}

		GD.PushError($"{Name} has no child state of type {typeof(T).Name}");
	}

	private void ChangeTo(State next)
	{
		Current?.Exit();
		Current = next;
		Current.Enter();
	}
}
