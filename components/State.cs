using Godot;

// Base class for one state (Idle, Move, Attack...). Add it as a child of a StateMachine.
public abstract partial class State : Node
{
	public StateMachine Machine { get; set; } = null!;

	// Called once when the state becomes active.
	public virtual void Enter() { }

	// Called once when the state stops being active.
	public virtual void Exit() { }

	// Called every physics frame while the state is active.
	public virtual void PhysicsUpdate(double delta) { }
}
