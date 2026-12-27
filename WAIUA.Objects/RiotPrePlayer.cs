using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class RiotPrePlayer
{
	[JsonPropertyName("Subject")]
	public Guid Subject { get; set; }

	[JsonPropertyName("CharacterID")]
	[JsonIgnore]
	public Guid CharacterId { get; set; }

	[JsonPropertyName("CharacterSelectionState")]
	public string CharacterSelectionState { get; set; }

	[JsonPropertyName("PregamePlayerState")]
	public string PregamePlayerState { get; set; }

	[JsonPropertyName("CompetitiveTier")]
	public long CompetitiveTier { get; set; }

	[JsonPropertyName("PlayerIdentity")]
	public PlayerIdentity PlayerIdentity { get; set; }

	[JsonPropertyName("SeasonalBadgeInfo")]
	public SeasonalBadgeInfo SeasonalBadgeInfo { get; set; }

	[JsonPropertyName("IsCaptain")]
	public bool IsCaptain { get; set; }
}
