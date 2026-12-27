using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class LaunchConfiguration
{
	[JsonPropertyName("arguments")]
	public string[] Arguments { get; set; }

	[JsonPropertyName("executable")]
	public string Executable { get; set; }

	[JsonPropertyName("locale")]
	public string Locale { get; set; }

	[JsonPropertyName("voiceLocale")]
	public object VoiceLocale { get; set; }

	[JsonPropertyName("workingDirectory")]
	public string WorkingDirectory { get; set; }
}
