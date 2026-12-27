using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class Level
{
	[JsonPropertyName("uuid")]
	public Guid Uuid { get; set; }

	[JsonPropertyName("sprayLevel")]
	public long SprayLevel { get; set; }

	[JsonPropertyName("displayName")]
	public string DisplayName { get; set; }

	[JsonPropertyName("displayIcon")]
	public Uri DisplayIcon { get; set; }

	[JsonPropertyName("assetPath")]
	public string AssetPath { get; set; }
}
