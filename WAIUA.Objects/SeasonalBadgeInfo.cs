using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class SeasonalBadgeInfo
{
	[JsonPropertyName("SeasonID")]
	public string SeasonId { get; set; }

	[JsonPropertyName("NumberOfWins")]
	public int NumberOfWins { get; set; }

	[JsonPropertyName("WinsByTier")]
	public object WinsByTier { get; set; }

	[JsonPropertyName("Rank")]
	public int Rank { get; set; }

	[JsonPropertyName("LeaderboardRank")]
	public int LeaderboardRank { get; set; }
}
