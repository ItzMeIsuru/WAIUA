using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class PartyIdResponse
{
	[JsonPropertyName("Subject")]
	public Guid Subject { get; set; }

	[JsonPropertyName("Version")]
	public long Version { get; set; }

	[JsonPropertyName("CurrentPartyID")]
	public Guid CurrentPartyId { get; set; }

	[JsonPropertyName("Invites")]
	public object Invites { get; set; }

	[JsonPropertyName("Requests")]
	public object[] Requests { get; set; }

	[JsonPropertyName("PlatformInfo")]
	public PlatformInfo PlatformInfo { get; set; }
}
