// Plays the "death" animation, then drops an item (maybe) and removes the enemy.
public partial class EnemyDeathState : EnemyState
{
	public override void Enter()
	{
		Enemy.Sprite.AnimationFinished += OnSmokeFinished;
		Enemy.Sprite.Play("death");
	}

	private void OnSmokeFinished()
	{
		Enemy.TryDropItem();
		Enemy.QueueFree();
	}
}
