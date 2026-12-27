using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class PresencesResponse
{
	[JsonPropertyName("presences")]
	public Presence[] Presences { get; set; }
}
