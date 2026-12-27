using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class PlatformInfo
{
	[JsonPropertyName("platformType")]
	public string PlatformType { get; set; }

	[JsonPropertyName("platformOS")]
	public string PlatformOs { get; set; }

	[JsonPropertyName("platformOSVersion")]
	public string PlatformOsVersion { get; set; }

	[JsonPropertyName("platformChipset")]
	public string PlatformChipset { get; set; }
}
