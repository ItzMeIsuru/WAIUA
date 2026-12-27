using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class TeamOne
{
	[JsonPropertyName("Subject")]
	public Guid Subject { get; set; }
}
