using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class MatchLoadoutsResponse
{
	[JsonPropertyName("Loadouts")]
	public LoadoutElement[] Loadouts { get; set; }
}
