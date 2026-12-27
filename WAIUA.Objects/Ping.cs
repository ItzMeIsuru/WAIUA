using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class Ping
{
	[JsonPropertyName("Ping")]
	public long PingPing { get; set; }

	[JsonPropertyName("GamePodID")]
	public string GamePodId { get; set; }
}
