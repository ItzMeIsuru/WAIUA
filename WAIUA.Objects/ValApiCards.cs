using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ValApiCards
{
	[JsonPropertyName("uuid")]
	public Guid Uuid { get; set; }

	[JsonPropertyName("displayName")]
	public string DisplayName { get; set; }

	[JsonPropertyName("isHiddenIfNotOwned")]
	public bool IsHiddenIfNotOwned { get; set; }

	[JsonPropertyName("themeUuid")]
	public Guid? ThemeUuid { get; set; }

	[JsonPropertyName("displayIcon")]
	public Uri DisplayIcon { get; set; }

	[JsonPropertyName("smallArt")]
	public Uri SmallArt { get; set; }

	[JsonPropertyName("wideArt")]
	public Uri WideArt { get; set; }

	[JsonPropertyName("largeArt")]
	public Uri LargeArt { get; set; }

	[JsonPropertyName("assetPath")]
	public string AssetPath { get; set; }
}
