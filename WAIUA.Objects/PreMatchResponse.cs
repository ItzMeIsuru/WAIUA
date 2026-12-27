using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class PreMatchResponse
{
	[JsonPropertyName("ID")]
	public Guid Id { get; set; }

	[JsonPropertyName("Version")]
	public long Version { get; set; }

	[JsonPropertyName("Teams")]
	public PreTeam[] Teams { get; set; }

	[JsonPropertyName("AllyTeam")]
	public PreTeam AllyTeam { get; set; }

	[JsonPropertyName("EnemyTeam")]
	public object EnemyTeam { get; set; }

	[JsonPropertyName("ObserverSubjects")]
	public object[] ObserverSubjects { get; set; }

	[JsonPropertyName("MatchCoaches")]
	public object[] MatchCoaches { get; set; }

	[JsonPropertyName("EnemyTeamSize")]
	public long EnemyTeamSize { get; set; }

	[JsonPropertyName("EnemyTeamLockCount")]
	public long EnemyTeamLockCount { get; set; }

	[JsonPropertyName("PregameState")]
	public string PregameState { get; set; }

	[JsonPropertyName("LastUpdated")]
	public string LastUpdated { get; set; }

	[JsonPropertyName("MapID")]
	public string MapId { get; set; }

	[JsonPropertyName("MapSelectPool")]
	public object[] MapSelectPool { get; set; }

	[JsonPropertyName("BannedMapIDs")]
	public object[] BannedMapIDs { get; set; }

	[JsonPropertyName("CastedVotes")]
	public object CastedVotes { get; set; }

	[JsonPropertyName("MapSelectSteps")]
	public object[] MapSelectSteps { get; set; }

	[JsonPropertyName("MapSelectStep")]
	public long MapSelectStep { get; set; }

	[JsonPropertyName("Team1")]
	public string Team1 { get; set; }

	[JsonPropertyName("GamePodID")]
	public string GamePodId { get; set; }

	[JsonPropertyName("Mode")]
	public string Mode { get; set; }

	[JsonPropertyName("VoiceSessionID")]
	public string VoiceSessionId { get; set; }

	[JsonPropertyName("MUCName")]
	public string MucName { get; set; }

	[JsonPropertyName("QueueID")]
	public string QueueId { get; set; }

	[JsonPropertyName("ProvisioningFlowID")]
	public string ProvisioningFlowId { get; set; }

	[JsonPropertyName("IsRanked")]
	public bool IsRanked { get; set; }

	[JsonPropertyName("PhaseTimeRemainingNS")]
	public long PhaseTimeRemainingNs { get; set; }

	[JsonPropertyName("StepTimeRemainingNS")]
	public long StepTimeRemainingNs { get; set; }

	[JsonPropertyName("altModesFlagADA")]
	public bool AltModesFlagAda { get; set; }

	[JsonPropertyName("TournamentMetadata")]
	public object TournamentMetadata { get; set; }
}
