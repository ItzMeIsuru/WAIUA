using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class Membership
{
	[JsonPropertyName("teamOne")]
	public TeamOne[] TeamOne { get; set; }

	[JsonPropertyName("teamTwo")]
	public object[] TeamTwo { get; set; }

	[JsonPropertyName("teamSpectate")]
	public object[] TeamSpectate { get; set; }

	[JsonPropertyName("teamOneCoaches")]
	public object[] TeamOneCoaches { get; set; }

	[JsonPropertyName("teamTwoCoaches")]
	public object[] TeamTwoCoaches { get; set; }
}
