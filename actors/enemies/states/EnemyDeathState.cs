// Plays the "death" animation, then removes the enemy.
public partial class EnemyDeathState : EnemyState
{
	public override void Enter()
	{
		Enemy.Sprite.AnimationFinished += Enemy.QueueFree;
		Enemy.Sprite.Play("death");
	}
}
