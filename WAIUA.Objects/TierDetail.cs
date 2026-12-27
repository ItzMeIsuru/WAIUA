using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class TierDetail
{
	[JsonPropertyName("rankedRatingThreshold")]
	public int RankedRatingThreshold { get; set; }

	[JsonPropertyName("startingPage")]
	public int StartingPage { get; set; }

	[JsonPropertyName("startingIndex")]
	public int StartingIndex { get; set; }
}
