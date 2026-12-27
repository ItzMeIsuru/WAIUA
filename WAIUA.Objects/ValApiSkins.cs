using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ValApiSkins
{
	[JsonPropertyName("uuid")]
	public Guid Uuid { get; set; }

	[JsonPropertyName("displayName")]
	public string DisplayName { get; set; }

	[JsonPropertyName("displayIcon")]
	public Uri DisplayIcon { get; set; }

	[JsonPropertyName("fullRender")]
	public Uri FullRender { get; set; }

	[JsonPropertyName("swatch")]
	public Uri Swatch { get; set; }

	[JsonPropertyName("streamedVideo")]
	public Uri StreamedVideo { get; set; }

	[JsonPropertyName("assetPath")]
	public string AssetPath { get; set; }

	public Dictionary<string, JsonElement>? ExtensionData { get; set; }
}
