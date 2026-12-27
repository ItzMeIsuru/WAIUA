using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ExternalSessionsResponse
{
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? ExtensionData { get; set; }
}
