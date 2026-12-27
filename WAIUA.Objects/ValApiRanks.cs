using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ValApiRanks
{
	[JsonPropertyName("uuid")]
	public Guid Uuid { get; set; }

	[JsonPropertyName("assetObjectName")]
	public string AssetObjectName { get; set; }

	[JsonPropertyName("tiers")]
	public Tier[] Tiers { get; set; }

	[JsonPropertyName("assetPath")]
	public string AssetPath { get; set; }

	public Dictionary<string, JsonElement>? ExtensionData { get; set; }
}
