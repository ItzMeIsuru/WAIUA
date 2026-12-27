using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class SeasonalInfoBySeasonId
{
	[JsonExtensionData]
	public Dictionary<string, JsonElement> Act { get; set; }
}
