using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class PartyResponse
{
	[JsonPropertyName("ID")]
	public Guid Id { get; set; }

	[JsonPropertyName("MUCName")]
	public string MucName { get; set; }

	[JsonPropertyName("VoiceRoomID")]
	public string VoiceRoomId { get; set; }

	[JsonPropertyName("Version")]
	public long Version { get; set; }

	[JsonPropertyName("ClientVersion")]
	public string ClientVersion { get; set; }

	[JsonPropertyName("Members")]
	public Member[] Members { get; set; }

	[JsonPropertyName("State")]
	public string State { get; set; }

	[JsonPropertyName("PreviousState")]
	public string PreviousState { get; set; }

	[JsonPropertyName("StateTransitionReason")]
	public string StateTransitionReason { get; set; }

	[JsonPropertyName("Accessibility")]
	public string Accessibility { get; set; }

	[JsonPropertyName("CustomGameData")]
	public CustomGameData CustomGameData { get; set; }

	[JsonPropertyName("MatchmakingData")]
	public MatchmakingData MatchmakingData { get; set; }

	[JsonPropertyName("Invites")]
	public object Invites { get; set; }

	[JsonPropertyName("Requests")]
	public object[] Requests { get; set; }

	[JsonPropertyName("QueueEntryTime")]
	public string QueueEntryTime { get; set; }

	[JsonPropertyName("ErrorNotification")]
	public ErrorNotification ErrorNotification { get; set; }

	[JsonPropertyName("RestrictedSeconds")]
	public long RestrictedSeconds { get; set; }

	[JsonPropertyName("EligibleQueues")]
	public string[] EligibleQueues { get; set; }

	[JsonPropertyName("QueueIneligibilities")]
	public object[] QueueIneligibilities { get; set; }

	[JsonPropertyName("CheatData")]
	public CheatData CheatData { get; set; }

	[JsonPropertyName("XPBonuses")]
	public object[] XpBonuses { get; set; }
}
