using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ValApiCardsResponse
{
	[JsonPropertyName("status")]
	public int Status { get; set; }

	[JsonPropertyName("data")]
	public ValApiCards[] Data { get; set; }
}
