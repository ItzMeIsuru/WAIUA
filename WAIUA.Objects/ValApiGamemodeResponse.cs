using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ValApiGamemodeResponse
{
	[JsonPropertyName("status")]
	public long Status { get; set; }

	[JsonPropertyName("data")]
	public ValApiGamemode[] Data { get; set; }
}
