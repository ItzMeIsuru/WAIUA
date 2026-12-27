using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class LoadoutLoadout
{
	[JsonPropertyName("Subject")]
	public Guid Subject { get; set; }

	[JsonPropertyName("Sprays")]
	public Sprays Sprays { get; set; }

	[JsonPropertyName("Expressions")]
	public Expressions Expressions { get; set; }

	[JsonPropertyName("ActiveExpressions")]
	public AesSelection[] ActiveExpressions { get; set; }

	[JsonPropertyName("Items")]
	public Dictionary<string, ItemValue> Items { get; set; }
}

public class Expressions
{
	[JsonPropertyName("AESSelections")]
	public AesSelection[] AesSelections { get; set; }
}

public class AesSelection
{
	[JsonPropertyName("SocketID")]
	public Guid SocketId { get; set; }

	[JsonPropertyName("AssetID")]
	public Guid AssetId { get; set; }

	[JsonPropertyName("TypeID")]
	public Guid TypeId { get; set; }
}
