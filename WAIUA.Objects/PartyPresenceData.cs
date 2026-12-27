using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class PartyPresenceData
{
	[JsonPropertyName("partyId")]
	public Guid PartyId { get; set; }
}
