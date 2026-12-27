using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class PreMatchLoadoutsResponse
{
	[JsonPropertyName("Loadouts")]
	public LoadoutLoadout[] Loadouts { get; set; }

	[JsonPropertyName("LoadoutsValid")]
	[JsonIgnore]
	public bool LoadoutsValid { get; set; }
}
