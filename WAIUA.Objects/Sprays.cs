using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class Sprays
{
	[JsonPropertyName("SpraySelections")]
	public SpraySelection[] SpraySelections { get; set; }
}
