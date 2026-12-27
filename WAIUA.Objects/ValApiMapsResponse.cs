using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ValApiMapsResponse
{
	[JsonPropertyName("status")]
	public int Status { get; set; }

	[JsonPropertyName("data")]
	public VapiMaps[] Data { get; set; }
}
