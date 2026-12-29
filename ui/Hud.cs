using Godot;

// Shows the player's health as hearts (one heart is 2 health points) and the kill counter.
public partial class Hud : CanvasLayer
{
	private const int PointsPerHeart = 2;
	private const int FrameSize = 16;
	private const int FramesPerPoint = 2; // the sheet goes in quarters: empty, 1/4, 1/2, 3/4, full

	[Export] public Player Player { get; set; } = null!;
	[Export] public EnemySpawner Spawner { get; set; } = null!;
	[Export] public Texture2D HeartSheet { get; set; } = null!;

	private HBoxContainer _hearts = null!;
	private Label _kills = null!;

	public override void _Ready()
	{
		_hearts = GetNode<HBoxContainer>("%Hearts");

		HealthComponent health = Player.Health;
		health.HealthChanged += UpdateHearts;
		UpdateHearts(health.Current, health.MaxHealth);

		_kills = GetNode<Label>("%Kills");
		Spawner.KillsChanged += UpdateKills;
		UpdateKills(Spawner.Kills, Spawner.Total);
	}

	private void UpdateKills(int kills, int total)
	{
		_kills.Text = $"SLIMES {kills}/{total}";
	}

	private void UpdateHearts(int current, int max)
	{
		int heartCount = Mathf.CeilToInt(max / (float)PointsPerHeart);
		while (_hearts.GetChildCount() < heartCount)
			_hearts.AddChild(new TextureRect { Texture = new AtlasTexture { Atlas = HeartSheet } });

		for (int i = 0; i < heartCount; i++)
		{
			int points = Mathf.Clamp(current - i * PointsPerHeart, 0, PointsPerHeart);
			var texture = (AtlasTexture)_hearts.GetChild<TextureRect>(i).Texture;
			texture.Region = new Rect2(points * FramesPerPoint * FrameSize, 0, FrameSize, FrameSize);
		}
	}
}
