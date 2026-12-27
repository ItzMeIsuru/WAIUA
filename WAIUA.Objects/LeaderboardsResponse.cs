using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class LeaderboardsResponse
{
	[JsonPropertyName("Deployment")]
	public string Deployment { get; set; }

	[JsonPropertyName("QueueID")]
	public string QueueId { get; set; }

	[JsonPropertyName("SeasonID")]
	public Guid SeasonId { get; set; }

	[JsonPropertyName("Players")]
	public object[] Players { get; set; }

	[JsonPropertyName("totalPlayers")]
	public int TotalPlayers { get; set; }

	[JsonPropertyName("immortalStartingPage")]
	public int ImmortalStartingPage { get; set; }

	[JsonPropertyName("immortalStartingIndex")]
	public int ImmortalStartingIndex { get; set; }

	[JsonPropertyName("topTierRRThreshold")]
	public int TopTierRrThreshold { get; set; }

	[JsonPropertyName("tierDetails")]
	public Dictionary<string, TierDetail> TierDetails { get; set; }

	[JsonPropertyName("startIndex")]
	public int StartIndex { get; set; }

	[JsonPropertyName("query")]
	public string Query { get; set; }
}
