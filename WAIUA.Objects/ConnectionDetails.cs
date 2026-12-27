using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ConnectionDetails
{
	[JsonPropertyName("GameServerHosts")]
	public string[] GameServerHosts { get; set; }

	[JsonPropertyName("GameServerHost")]
	public string GameServerHost { get; set; }

	[JsonPropertyName("GameServerPort")]
	public int GameServerPort { get; set; }

	[JsonPropertyName("GameServerObfuscatedIP")]
	public long GameServerObfuscatedIp { get; set; }

	[JsonPropertyName("GameClientHash")]
	public long GameClientHash { get; set; }

	[JsonPropertyName("PlayerKey")]
	public string PlayerKey { get; set; }
}
