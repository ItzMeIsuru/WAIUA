using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class VapiVersion
{
	[JsonPropertyName("manifestId")]
	public string ManifestId { get; set; }

	[JsonPropertyName("branch")]
	public string Branch { get; set; }

	[JsonPropertyName("version")]
	public string Version { get; set; }

	[JsonPropertyName("buildVersion")]
	public long BuildVersion { get; set; }

	[JsonPropertyName("riotClientVersion")]
	public string RiotClientVersion { get; set; }

	[JsonPropertyName("buildDate")]
	public string BuildDate { get; set; }
}
