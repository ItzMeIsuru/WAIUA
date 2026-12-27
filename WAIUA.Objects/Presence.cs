using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class Presence
{
	[JsonPropertyName("actor")]
	public string Actor { get; set; }

	[JsonPropertyName("basic")]
	public string Basic { get; set; }

	[JsonPropertyName("details")]
	public string Details { get; set; }

	[JsonPropertyName("game_name")]
	public string GameName { get; set; }

	[JsonPropertyName("game_tag")]
	public string GameTag { get; set; }

	[JsonPropertyName("location")]
	public string Location { get; set; }

	[JsonPropertyName("msg")]
	public string Msg { get; set; }

	[JsonPropertyName("name")]
	public string Name { get; set; }

	[JsonPropertyName("patchline")]
	public string Patchline { get; set; }

	[JsonPropertyName("pid")]
	public string Pid { get; set; }

	[JsonPropertyName("platform")]
	public string Platform { get; set; }

	[JsonPropertyName("private")]
	public string Private { get; set; }

	[JsonPropertyName("privateJwt")]
	public object PrivateJwt { get; set; }

	[JsonPropertyName("product")]
	public string Product { get; set; }

	[JsonPropertyName("puuid")]
	public Guid Puuid { get; set; }

	[JsonPropertyName("region")]
	public string Region { get; set; }

	[JsonPropertyName("resource")]
	public string Resource { get; set; }

	[JsonPropertyName("state")]
	public string State { get; set; }

	[JsonPropertyName("summary")]
	public string Summary { get; set; }

	[JsonPropertyName("time")]
	[JsonIgnore]
	public long Time { get; set; }
}
