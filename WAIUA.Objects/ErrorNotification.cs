using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class ErrorNotification
{
	[JsonPropertyName("ErrorType")]
	public string ErrorType { get; set; }

	[JsonPropertyName("ErroredPlayers")]
	public object ErroredPlayers { get; set; }
}
