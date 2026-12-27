using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class MmrResponse
{
	[JsonPropertyName("Version")]
	public long Version { get; set; }

	[JsonPropertyName("Subject")]
	public Guid Subject { get; set; }

	[JsonPropertyName("NewPlayerExperienceFinished")]
	public bool NewPlayerExperienceFinished { get; set; }

	[JsonPropertyName("QueueSkills")]
	public QueueSkills QueueSkills { get; set; }

	[JsonPropertyName("LatestCompetitiveUpdate")]
	public CompetitiveUpdates LatestCompetitiveUpdate { get; set; }

	[JsonPropertyName("IsLeaderboardAnonymized")]
	public bool IsLeaderboardAnonymized { get; set; }

	[JsonPropertyName("IsActRankBadgeHidden")]
	public bool IsActRankBadgeHidden { get; set; }
}
