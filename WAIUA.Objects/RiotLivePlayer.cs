using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class RiotLivePlayer
{
	[JsonPropertyName("Subject")]
	public Guid Subject { get; set; }

	[JsonPropertyName("TeamID")]
	public string TeamId { get; set; }

	[JsonPropertyName("CharacterID")]
	public Guid CharacterId { get; set; }

	[JsonPropertyName("PlayerIdentity")]
	public PlayerIdentity PlayerIdentity { get; set; }

	[JsonPropertyName("SeasonalBadgeInfo")]
	public SeasonalBadgeInfo SeasonalBadgeInfo { get; set; }

	[JsonPropertyName("IsCoach")]
	public bool IsCoach { get; set; }
}
