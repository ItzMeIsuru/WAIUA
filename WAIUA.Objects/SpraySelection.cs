using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class SpraySelection
{
	[JsonPropertyName("SocketID")]
	public Guid SocketId { get; set; }

	[JsonPropertyName("SprayID")]
	public Guid SprayId { get; set; }

	[JsonPropertyName("LevelID")]
	public Guid LevelId { get; set; }
}
