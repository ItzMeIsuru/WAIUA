using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class PlayerIdentity
{
	[JsonPropertyName("Subject")]
	public Guid Subject { get; set; }

	[JsonPropertyName("PlayerCardID")]
	public Guid PlayerCardId { get; set; }

	[JsonPropertyName("PlayerTitleID")]
	public Guid PlayerTitleId { get; set; }

	[JsonPropertyName("AccountLevel")]
	public int AccountLevel { get; set; }

	[JsonPropertyName("PreferredLevelBorderID")]
	public Guid PreferredLevelBorderId { get; set; }

	[JsonPropertyName("Incognito")]
	public bool Incognito { get; set; }

	[JsonPropertyName("HideAccountLevel")]
	public bool HideAccountLevel { get; set; }
}
