using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ExternalSessions
{
	[JsonPropertyName("exitCode")]
	public int ExitCode { get; set; }

	[JsonPropertyName("exitReason")]
	public object ExitReason { get; set; }

	[JsonPropertyName("isInternal")]
	public bool IsInternal { get; set; }

	[JsonPropertyName("launchConfiguration")]
	public LaunchConfiguration LaunchConfiguration { get; set; }

	[JsonPropertyName("patchlineFullName")]
	public string PatchlineFullName { get; set; }

	[JsonPropertyName("patchlineId")]
	public string PatchlineId { get; set; }

	[JsonPropertyName("phase")]
	public string Phase { get; set; }

	[JsonPropertyName("productId")]
	public string ProductId { get; set; }

	[JsonPropertyName("version")]
	public string Version { get; set; }
}
