using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class Event
{
	[JsonPropertyName("ID")]
	public Guid Id { get; set; }

	[JsonPropertyName("Name")]
	public string Name { get; set; }

	[JsonPropertyName("StartTime")]
	public string StartTime { get; set; }

	[JsonPropertyName("EndTime")]
	public string EndTime { get; set; }

	[JsonPropertyName("IsActive")]
	public bool IsActive { get; set; }

	[JsonPropertyName("DevelopmentOnly")]
	public bool DevelopmentOnly { get; set; }

	[JsonPropertyName("Type")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Type { get; set; }
}
