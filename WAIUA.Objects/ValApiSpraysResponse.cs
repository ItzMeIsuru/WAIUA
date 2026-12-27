using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ValApiSpraysResponse
{
	[JsonPropertyName("status")]
	public long Status { get; set; }

	[JsonPropertyName("data")]
	public Datum[] Data { get; set; }
}
