using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class PreTeam
{
	[JsonPropertyName("TeamID")]
	public string TeamId { get; set; }

	[JsonPropertyName("Players")]
	public RiotPrePlayer[] Players { get; set; }
}
