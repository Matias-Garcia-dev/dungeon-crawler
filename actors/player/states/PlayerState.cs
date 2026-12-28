// Base class for the player's states: gives them access to the Player.
public abstract partial class PlayerState : State
{
	protected Player Player => GetOwner<Player>();
}
