using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class Member
{
	[JsonPropertyName("Subject")]
	public Guid Subject { get; set; }

	[JsonPropertyName("CompetitiveTier")]
	public long CompetitiveTier { get; set; }

	[JsonPropertyName("PlayerIdentity")]
	public PlayerIdentity PlayerIdentity { get; set; }

	[JsonPropertyName("SeasonalBadgeInfo")]
	public object SeasonalBadgeInfo { get; set; }

	[JsonPropertyName("IsOwner")]
	public bool IsOwner { get; set; }

	[JsonPropertyName("QueueEligibleRemainingAccountLevels")]
	public long QueueEligibleRemainingAccountLevels { get; set; }

	[JsonPropertyName("Pings")]
	public Ping[] Pings { get; set; }

	[JsonPropertyName("IsReady")]
	public bool IsReady { get; set; }

	[JsonPropertyName("IsModerator")]
	public bool IsModerator { get; set; }

	[JsonPropertyName("UseBroadcastHUD")]
	public bool UseBroadcastHud { get; set; }

	[JsonPropertyName("PlatformType")]
	public string PlatformType { get; set; }
}
