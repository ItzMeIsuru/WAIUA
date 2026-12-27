using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class MatchHistoryResponse
{
	[JsonPropertyName("History")]
	public MatchHistoryEntry[] History { get; set; }
}

public class MatchHistoryEntry
{
	[JsonPropertyName("MatchID")]
	public Guid MatchId { get; set; }

	[JsonPropertyName("GameStartTime")]
	public long GameStartTime { get; set; }

	[JsonPropertyName("QueueID")]
	public string QueueId { get; set; }
}

public class MatchDetailsResponse
{
	[JsonPropertyName("players")]
	public MatchDetailPlayer[] Players { get; set; }
}

public class MatchDetailPlayer
{
	[JsonPropertyName("subject")]
	public Guid Subject { get; set; }

	[JsonPropertyName("stats")]
	public MatchDetailStats Stats { get; set; }
}

public class MatchDetailStats
{
	[JsonPropertyName("score")]
	public int Score { get; set; }

	[JsonPropertyName("roundsPlayed")]
	public int RoundsPlayed { get; set; }

	[JsonPropertyName("kills")]
	public int Kills { get; set; }

	[JsonPropertyName("deaths")]
	public int Deaths { get; set; }

	[JsonPropertyName("assists")]
	public int Assists { get; set; }
}

public class ValApiFlexResponse
{
	[JsonPropertyName("status")]
	public long Status { get; set; }

	[JsonPropertyName("data")]
	public ValApiFlex[] Data { get; set; }
}

public class ValApiFlex
{
	[JsonPropertyName("uuid")]
	public Guid Uuid { get; set; }

	[JsonPropertyName("displayName")]
	public string DisplayName { get; set; }

	[JsonPropertyName("displayIcon")]
	public Uri DisplayIcon { get; set; }
}

public class ValApiWeaponSkinsResponse
{
	[JsonPropertyName("status")]
	public long Status { get; set; }

	[JsonPropertyName("data")]
	public ValApiWeaponSkin[] Data { get; set; }
}

public class ValApiWeaponSkin
{
	[JsonPropertyName("uuid")]
	public Guid Uuid { get; set; }

	[JsonPropertyName("displayName")]
	public string DisplayName { get; set; }

	[JsonPropertyName("displayIcon")]
	public Uri DisplayIcon { get; set; }

	[JsonPropertyName("chromas")]
	public ValApiSkins[] Chromas { get; set; }
}
