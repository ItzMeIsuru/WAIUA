using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class Competitive
{
	[JsonPropertyName("TotalGamesNeededForRating")]
	public int TotalGamesNeededForRating { get; set; }

	[JsonPropertyName("TotalGamesNeededForLeaderboard")]
	public int TotalGamesNeededForLeaderboard { get; set; }

	[JsonPropertyName("CurrentSeasonGamesNeededForRating")]
	public int CurrentSeasonGamesNeededForRating { get; set; }

	[JsonPropertyName("SeasonalInfoBySeasonID")]
	public SeasonalInfoBySeasonId SeasonalInfoBySeasonId { get; set; }
}
