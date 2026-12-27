using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class CheatData
{
	[JsonPropertyName("GamePodOverride")]
	public string GamePodOverride { get; set; }

	[JsonPropertyName("ForcePostGameProcessing")]
	public bool ForcePostGameProcessing { get; set; }
}
