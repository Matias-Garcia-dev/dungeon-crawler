using System.Collections.Generic;
using System.Linq;
using Godot;

// One screen of the dungeon. Doors go under "Doors", enemy places under "SpawnPoints".
public partial class Room : Node2D
{
	public IEnumerable<Door> Doors => GetNode("Doors").GetChildren().OfType<Door>();
	public IEnumerable<Marker2D> SpawnPoints => GetNode("SpawnPoints").GetChildren().OfType<Marker2D>();

	public Door GetDoor(string name)
	{
		return GetNode<Door>($"Doors/{name}");
	}
}
