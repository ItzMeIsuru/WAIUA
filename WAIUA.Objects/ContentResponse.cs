using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ContentResponse
{
	[JsonPropertyName("DisabledIDs")]
	public object[] DisabledIDs { get; set; }

	[JsonPropertyName("Seasons")]
	public Event[] Seasons { get; set; }

	[JsonPropertyName("Events")]
	public Event[] Events { get; set; }
}
