using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class SocketItem
{
	[JsonPropertyName("ID")]
	public Guid Id { get; set; }

	[JsonPropertyName("TypeID")]
	public Guid TypeId { get; set; }
}
