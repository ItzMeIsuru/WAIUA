using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class MatchPresenceData
{
	[JsonPropertyName("matchMap")]
	public string? MatchMap { get; set; }

	[JsonPropertyName("provisioningFlow")]
	public string? ProvisioningFlow { get; set; }

	[JsonPropertyName("queueId")]
	public string? QueueId { get; set; }

	[JsonPropertyName("sessionLoopState")]
	public string? SessionLoopState { get; set; }
}
