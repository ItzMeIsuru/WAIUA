using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class CompetitiveUpdatesResponse
{
	[JsonPropertyName("Version")]
	public long Version { get; set; }

	[JsonPropertyName("Subject")]
	public Guid Subject { get; set; }

	[JsonPropertyName("Matches")]
	public CompetitiveUpdates[] Matches { get; set; }
}
