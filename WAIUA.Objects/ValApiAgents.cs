using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ValApiAgents
{
	[JsonPropertyName("uuid")]
	public Guid Uuid { get; set; }

	[JsonPropertyName("displayName")]
	public string DisplayName { get; set; }

	[JsonPropertyName("description")]
	public string Description { get; set; }

	[JsonPropertyName("developerName")]
	public string DeveloperName { get; set; }

	[JsonPropertyName("characterTags")]
	public string[] CharacterTags { get; set; }

	[JsonPropertyName("displayIcon")]
	public Uri DisplayIcon { get; set; }

	[JsonPropertyName("displayIconSmall")]
	public Uri DisplayIconSmall { get; set; }

	[JsonPropertyName("bustPortrait")]
	public Uri BustPortrait { get; set; }

	[JsonPropertyName("fullPortrait")]
	public Uri FullPortrait { get; set; }

	[JsonPropertyName("killfeedPortrait")]
	public Uri KillfeedPortrait { get; set; }

	[JsonPropertyName("background")]
	public Uri Background { get; set; }

	[JsonPropertyName("assetPath")]
	public string AssetPath { get; set; }

	[JsonPropertyName("isFullPortraitRightFacing")]
	public bool IsFullPortraitRightFacing { get; set; }

	[JsonPropertyName("isPlayableCharacter")]
	public bool IsPlayableCharacter { get; set; }

	[JsonPropertyName("isAvailableForTest")]
	public bool IsAvailableForTest { get; set; }

	[JsonPropertyName("isBaseContent")]
	public bool IsBaseContent { get; set; }

	public Dictionary<string, JsonElement>? ExtensionData { get; set; }
}
