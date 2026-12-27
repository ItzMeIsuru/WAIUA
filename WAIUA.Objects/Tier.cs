using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class Tier
{
	[JsonPropertyName("tier")]
	public int TierTier { get; set; }

	[JsonPropertyName("tierName")]
	public string TierName { get; set; }

	[JsonPropertyName("division")]
	public string Division { get; set; }

	[JsonPropertyName("divisionName")]
	public string DivisionName { get; set; }

	[JsonPropertyName("smallIcon")]
	public Uri SmallIcon { get; set; }

	[JsonPropertyName("largeIcon")]
	public Uri LargeIcon { get; set; }

	[JsonPropertyName("rankTriangleDownIcon")]
	public Uri RankTriangleDownIcon { get; set; }

	[JsonPropertyName("rankTriangleUpIcon")]
	public Uri RankTriangleUpIcon { get; set; }

	public Dictionary<string, JsonElement>? ExtensionData { get; set; }
}
