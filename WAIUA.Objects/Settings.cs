using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class Settings
{
	[JsonPropertyName("Map")]
	public string Map { get; set; }

	[JsonPropertyName("Mode")]
	public string Mode { get; set; }

	[JsonPropertyName("UseBots")]
	public bool UseBots { get; set; }

	[JsonPropertyName("GamePod")]
	public string GamePod { get; set; }

	[JsonPropertyName("GameRules")]
	public GameRules GameRules { get; set; }
}
