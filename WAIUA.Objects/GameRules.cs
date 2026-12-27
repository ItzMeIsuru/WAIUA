using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class GameRules
{
	[JsonPropertyName("AllowGameModifiers")]
	public string AllowGameModifiers { get; set; }
}
