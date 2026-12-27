using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class CompetitiveUpdates
{
	[JsonPropertyName("MatchID")]
	public Guid MatchId { get; set; }

	[JsonPropertyName("MapID")]
	public string MapId { get; set; }

	[JsonPropertyName("SeasonID")]
	[JsonIgnore]
	public string? SeasonId { get; set; }

	[JsonPropertyName("MatchStartTime")]
	public long MatchStartTime { get; set; }

	[JsonPropertyName("TierAfterUpdate")]
	public int TierAfterUpdate { get; set; }

	[JsonPropertyName("TierBeforeUpdate")]
	public int TierBeforeUpdate { get; set; }

	[JsonPropertyName("RankedRatingAfterUpdate")]
	public int RankedRatingAfterUpdate { get; set; }

	[JsonPropertyName("RankedRatingBeforeUpdate")]
	public int RankedRatingBeforeUpdate { get; set; }

	[JsonPropertyName("RankedRatingEarned")]
	public int RankedRatingEarned { get; set; }

	[JsonPropertyName("RankedRatingPerformanceBonus")]
	public int RankedRatingPerformanceBonus { get; set; }

	[JsonPropertyName("CompetitiveMovement")]
	public string CompetitiveMovement { get; set; }

	[JsonPropertyName("AFKPenalty")]
	public int AfkPenalty { get; set; }
}
