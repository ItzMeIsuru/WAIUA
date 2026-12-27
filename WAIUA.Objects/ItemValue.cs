using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ItemValue
{
	[JsonPropertyName("ID")]
	public Guid Id { get; set; }

	[JsonPropertyName("TypeID")]
	public Guid TypeId { get; set; }

	[JsonPropertyName("Sockets")]
	public Dictionary<string, Socket> Sockets { get; set; }
}
