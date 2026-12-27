using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class VapiMaps
{
	[JsonPropertyName("uuid")]
	public Guid Uuid { get; set; }

	[JsonPropertyName("displayName")]
	public string DisplayName { get; set; }

	[JsonPropertyName("coordinates")]
	public string Coordinates { get; set; }

	[JsonPropertyName("displayIcon")]
	public Uri DisplayIcon { get; set; }

	[JsonPropertyName("listViewIcon")]
	public Uri ListViewIcon { get; set; }

	[JsonPropertyName("splash")]
	public Uri Splash { get; set; }

	[JsonPropertyName("assetPath")]
	public string AssetPath { get; set; }

	[JsonPropertyName("mapUrl")]
	public string MapUrl { get; set; }

	[JsonPropertyName("xMultiplier")]
	public double XMultiplier { get; set; }

	[JsonPropertyName("yMultiplier")]
	public double YMultiplier { get; set; }

	[JsonPropertyName("xScalarToAdd")]
	public double XScalarToAdd { get; set; }

	[JsonPropertyName("yScalarToAdd")]
	public double YScalarToAdd { get; set; }

	[JsonExtensionData]
	public Dictionary<string, JsonElement>? ExtensionData { get; set; }
}
