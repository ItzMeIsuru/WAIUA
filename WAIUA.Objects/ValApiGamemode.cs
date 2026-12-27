using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ValApiGamemode
{
	[JsonPropertyName("uuid")]
	public Guid Uuid { get; set; }

	[JsonPropertyName("displayName")]
	public string DisplayName { get; set; }

	[JsonPropertyName("duration")]
	public string Duration { get; set; }

	[JsonPropertyName("allowsMatchTimeouts")]
	public bool AllowsMatchTimeouts { get; set; }

	[JsonPropertyName("isTeamVoiceAllowed")]
	public bool IsTeamVoiceAllowed { get; set; }

	[JsonPropertyName("isMinimapHidden")]
	public bool IsMinimapHidden { get; set; }

	[JsonPropertyName("orbCount")]
	public long OrbCount { get; set; }

	[JsonPropertyName("teamRoles")]
	public string[] TeamRoles { get; set; }

	public Dictionary<string, JsonElement>? ExtensionData { get; set; }

	[JsonPropertyName("displayIcon")]
	public Uri DisplayIcon { get; set; }

	[JsonPropertyName("assetPath")]
	public string AssetPath { get; set; }
}
