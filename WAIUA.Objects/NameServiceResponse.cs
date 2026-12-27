using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class NameServiceResponse
{
	[JsonPropertyName("DisplayName")]
	public string DisplayName { get; set; }

	[JsonPropertyName("Subject")]
	public Guid Subject { get; set; }

	[JsonPropertyName("GameName")]
	public string GameName { get; set; }

	[JsonPropertyName("TagLine")]
	public string TagLine { get; set; }
}
