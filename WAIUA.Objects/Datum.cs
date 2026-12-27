using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class Datum
{
	[JsonPropertyName("uuid")]
	public Guid Uuid { get; set; }

	[JsonPropertyName("displayName")]
	public string DisplayName { get; set; }

	[JsonPropertyName("category")]
	[JsonIgnore]
	public string? Category { get; set; }

	[JsonPropertyName("themeUuid")]
	public Guid? ThemeUuid { get; set; }

	[JsonPropertyName("displayIcon")]
	public Uri DisplayIcon { get; set; }

	[JsonPropertyName("fullIcon")]
	public Uri FullIcon { get; set; }

	[JsonPropertyName("fullTransparentIcon")]
	public Uri FullTransparentIcon { get; set; }

	[JsonPropertyName("animationPng")]
	public Uri AnimationPng { get; set; }

	[JsonPropertyName("animationGif")]
	public Uri AnimationGif { get; set; }

	[JsonPropertyName("assetPath")]
	public string AssetPath { get; set; }

	[JsonPropertyName("levels")]
	public Level[] Levels { get; set; }
}
