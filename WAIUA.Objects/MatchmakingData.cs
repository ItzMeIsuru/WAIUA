using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class MatchmakingData
{
	[JsonPropertyName("QueueID")]
	public string QueueId { get; set; }

	[JsonPropertyName("PreferredGamePods")]
	public string[] PreferredGamePods { get; set; }

	[JsonPropertyName("SkillDisparityRRPenalty")]
	public long SkillDisparityRrPenalty { get; set; }
}
