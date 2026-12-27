using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class LiveMatchResponse
{
	[JsonPropertyName("MatchID")]
	public Guid MatchId { get; set; }

	[JsonPropertyName("Version")]
	public long Version { get; set; }

	[JsonPropertyName("State")]
	public string State { get; set; }

	[JsonPropertyName("MapID")]
	public string MapId { get; set; }

	[JsonPropertyName("ModeID")]
	public string ModeId { get; set; }

	[JsonPropertyName("ProvisioningFlow")]
	public string ProvisioningFlow { get; set; }

	[JsonPropertyName("GamePodID")]
	public string GamePodId { get; set; }

	[JsonPropertyName("AllMUCName")]
	public string AllMucName { get; set; }

	[JsonPropertyName("TeamMUCName")]
	public string TeamMucName { get; set; }

	[JsonPropertyName("TeamVoiceID")]
	public string TeamVoiceId { get; set; }

	[JsonPropertyName("IsReconnectable")]
	public bool IsReconnectable { get; set; }

	[JsonPropertyName("ConnectionDetails")]
	public ConnectionDetails ConnectionDetails { get; set; }

	[JsonPropertyName("PostGameDetails")]
	[JsonIgnore]
	public object PostGameDetails { get; set; }

	[JsonPropertyName("Players")]
	public RiotLivePlayer[] Players { get; set; }

	[JsonPropertyName("MatchmakingData")]
	[JsonIgnore]
	public object MatchmakingData { get; set; }
}
