using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ValApiRanksResponse
{
	[JsonPropertyName("status")]
	public int Status { get; set; }

	[JsonPropertyName("data")]
	public ValApiRanks[] Data { get; set; }
}
