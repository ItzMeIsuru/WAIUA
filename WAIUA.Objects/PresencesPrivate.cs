using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class PresencesPrivate
{
	[JsonPropertyName("isValid")]
	public bool IsValid { get; set; }

	[JsonPropertyName("sessionLoopState")]
	public string SessionLoopState { get; set; }

	[JsonPropertyName("partyOwnerSessionLoopState")]
	public string PartyOwnerSessionLoopState { get; set; }

	[JsonPropertyName("customGameName")]
	public string CustomGameName { get; set; }

	[JsonPropertyName("customGameTeam")]
	public string CustomGameTeam { get; set; }

	[JsonPropertyName("partyOwnerMatchMap")]
	public string PartyOwnerMatchMap { get; set; }

	[JsonPropertyName("partyOwnerMatchCurrentTeam")]
	public string PartyOwnerMatchCurrentTeam { get; set; }

	[JsonPropertyName("partyOwnerMatchScoreAllyTeam")]
	public int PartyOwnerMatchScoreAllyTeam { get; set; }

	[JsonPropertyName("partyOwnerMatchScoreEnemyTeam")]
	public int PartyOwnerMatchScoreEnemyTeam { get; set; }

	[JsonPropertyName("partyOwnerProvisioningFlow")]
	public string PartyOwnerProvisioningFlow { get; set; }

	[JsonPropertyName("provisioningFlow")]
	public string ProvisioningFlow { get; set; }

	[JsonPropertyName("matchMap")]
	public string MatchMap { get; set; }

	[JsonPropertyName("partyId")]
	public Guid PartyId { get; set; }

	[JsonPropertyName("isPartyOwner")]
	public bool IsPartyOwner { get; set; }

	[JsonPropertyName("partyState")]
	public string PartyState { get; set; }

	[JsonPropertyName("partyAccessibility")]
	public string PartyAccessibility { get; set; }

	[JsonPropertyName("maxPartySize")]
	public int MaxPartySize { get; set; }

	[JsonPropertyName("queueId")]
	public string QueueId { get; set; }

	[JsonPropertyName("partyLFM")]
	public bool PartyLfm { get; set; }

	[JsonPropertyName("partyClientVersion")]
	public string PartyClientVersion { get; set; }

	[JsonPropertyName("partySize")]
	public int PartySize { get; set; }

	[JsonPropertyName("tournamentId")]
	public string TournamentId { get; set; }

	[JsonPropertyName("rosterId")]
	public string RosterId { get; set; }

	[JsonPropertyName("partyVersion")]
	public long PartyVersion { get; set; }

	[JsonPropertyName("queueEntryTime")]
	public string QueueEntryTime { get; set; }

	[JsonPropertyName("playerCardId")]
	public Guid PlayerCardId { get; set; }

	[JsonPropertyName("playerTitleId")]
	[JsonIgnore]
	public Guid PlayerTitleId { get; set; }

	[JsonPropertyName("preferredLevelBorderId")]
	public string PreferredLevelBorderId { get; set; }

	[JsonPropertyName("accountLevel")]
	public int AccountLevel { get; set; }

	[JsonPropertyName("competitiveTier")]
	public int CompetitiveTier { get; set; }

	[JsonPropertyName("leaderboardPosition")]
	public int LeaderboardPosition { get; set; }

	[JsonPropertyName("isIdle")]
	public bool IsIdle { get; set; }

	[JsonPropertyName("matchPresenceData")]
	public MatchPresenceData? MatchPresenceData { get; set; }

	[JsonPropertyName("partyPresenceData")]
	public PartyPresenceData? PartyPresenceData { get; set; }
}
