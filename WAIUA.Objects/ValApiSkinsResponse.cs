using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ValApiSkinsResponse
{
	[JsonPropertyName("status")]
	public int Status { get; set; }

	[JsonPropertyName("data")]
	public ValApiSkins[] Data { get; set; }
}
