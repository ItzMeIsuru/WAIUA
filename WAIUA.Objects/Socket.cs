using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class Socket
{
	[JsonPropertyName("ID")]
	public Guid Id { get; set; }

	[JsonPropertyName("Item")]
	public SocketItem Item { get; set; }
}
