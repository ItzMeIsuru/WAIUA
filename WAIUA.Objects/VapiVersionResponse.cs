using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class VapiVersionResponse
{
	[JsonPropertyName("status")]
	public int Status { get; set; }

	[JsonPropertyName("data")]
	public VapiVersion Data { get; set; }
}
