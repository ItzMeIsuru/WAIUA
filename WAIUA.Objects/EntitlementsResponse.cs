using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class EntitlementsResponse
{
	[JsonPropertyName("accessToken")]
	public string AccessToken { get; set; }

	[JsonPropertyName("entitlements")]
	public object[] Entitlements { get; set; }

	[JsonPropertyName("issuer")]
	public Uri Issuer { get; set; }

	[JsonPropertyName("subject")]
	public Guid Subject { get; set; }

	[JsonPropertyName("token")]
	public string Token { get; set; }
}
