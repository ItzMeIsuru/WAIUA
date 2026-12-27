using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class QueueSkills
{
	[JsonPropertyName("competitive")]
	public Competitive Competitive { get; set; }

	[JsonPropertyName("custom")]
	public Custom Custom { get; set; }

	[JsonPropertyName("deathmatch")]
	public Custom Deathmatch { get; set; }

	[JsonPropertyName("ggteam")]
	public Custom Ggteam { get; set; }

	[JsonPropertyName("newmap")]
	public Custom Newmap { get; set; }

	[JsonPropertyName("onefa")]
	public Custom Onefa { get; set; }

	[JsonPropertyName("seeding")]
	public Seeding Seeding { get; set; }

	[JsonPropertyName("snowball")]
	public Custom Snowball { get; set; }

	[JsonPropertyName("spikerush")]
	public Custom Spikerush { get; set; }

	[JsonPropertyName("unrated")]
	public Custom Unrated { get; set; }
}
