using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class LoadoutElement
{
	[JsonPropertyName("Subject")]
	public Guid Subject { get; set; }

	[JsonPropertyName("CharacterID")]
	public Guid CharacterId { get; set; }

	[JsonPropertyName("Loadout")]
	public LoadoutLoadout Loadout { get; set; }
}
