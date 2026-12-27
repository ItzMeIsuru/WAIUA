using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ActInfo
{
	[JsonPropertyName("SeasonID")]
	public string SeasonId { get; set; }

	[JsonPropertyName("NumberOfWins")]
	public int NumberOfWins { get; set; }

	[JsonPropertyName("NumberOfWinsWithPlacements")]
	public int NumberOfWinsWithPlacements { get; set; }

	[JsonPropertyName("NumberOfGames")]
	public int NumberOfGames { get; set; }

	[JsonPropertyName("Rank")]
	public int Rank { get; set; }

	[JsonPropertyName("CapstoneWins")]
	public int CapstoneWins { get; set; }

	[JsonPropertyName("LeaderboardRank")]
	public int LeaderboardRank { get; set; }

	[JsonPropertyName("CompetitiveTier")]
	public int CompetitiveTier { get; set; }

	[JsonPropertyName("RankedRating")]
	public int RankedRating { get; set; }

	[JsonPropertyName("WinsByTier")]
	public Dictionary<string, int> WinsByTier { get; set; }

	[JsonPropertyName("GamesNeededForRating")]
	public int GamesNeededForRating { get; set; }

	[JsonPropertyName("TotalWinsNeededForRank")]
	public int TotalWinsNeededForRank { get; set; }
}
