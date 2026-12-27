using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ValApiAgentsResponse
{
	[JsonPropertyName("status")]
	public int Status { get; set; }

	[JsonPropertyName("data")]
	public ValApiAgents[] Data { get; set; }
}
