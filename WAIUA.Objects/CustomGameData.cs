using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class CustomGameData
{
	[JsonPropertyName("Settings")]
	public Settings Settings { get; set; }

	[JsonPropertyName("Membership")]
	public Membership Membership { get; set; }

	[JsonPropertyName("MaxPartySize")]
	public long MaxPartySize { get; set; }

	[JsonPropertyName("AutobalanceEnabled")]
	public bool AutobalanceEnabled { get; set; }

	[JsonPropertyName("AutobalanceMinPlayers")]
	public long AutobalanceMinPlayers { get; set; }
}
