using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class MatchIDResponse
{
	[JsonPropertyName("Subject")]
	public Guid Subject { get; set; }

	[JsonPropertyName("MatchID")]
	public Guid MatchId { get; set; }

	[JsonPropertyName("Version")]
	public long Version { get; set; }
}
