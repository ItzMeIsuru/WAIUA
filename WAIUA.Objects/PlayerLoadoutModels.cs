using System;
using System.Text.Json.Serialization;

namespace WAIUA.Objects;

public class PlayerLoadoutResponse
{
	[JsonPropertyName("Subject")]
	public Guid Subject { get; set; }

	[JsonPropertyName("Version")]
	public long Version { get; set; }

	[JsonPropertyName("Guns")]
	public PlayerLoadoutGun[] Guns { get; set; }

	[JsonPropertyName("Sprays")]
	public PlayerLoadoutSpray[] Sprays { get; set; }

	[JsonPropertyName("Expressions")]
	public Expressions Expressions { get; set; }

	[JsonPropertyName("ActiveExpressions")]
	public AesSelection[] ActiveExpressions { get; set; }

	[JsonPropertyName("Identity")]
	public PlayerLoadoutIdentity Identity { get; set; }
}

public class PlayerLoadoutGun
{
	[JsonPropertyName("ID")]
	public Guid Id { get; set; }

	[JsonPropertyName("SkinID")]
	public Guid SkinId { get; set; }

	[JsonPropertyName("SkinLevelID")]
	public Guid SkinLevelId { get; set; }

	[JsonPropertyName("ChromaID")]
	public Guid ChromaId { get; set; }
}

public class PlayerLoadoutSpray
{
	[JsonPropertyName("EquipSlotID")]
	public Guid EquipSlotId { get; set; }

	[JsonPropertyName("SprayID")]
	public Guid SprayId { get; set; }

	[JsonPropertyName("SprayLevelID")]
	public Guid? SprayLevelId { get; set; }
}

public class PlayerLoadoutIdentity
{
	[JsonPropertyName("PlayerCardID")]
	public Guid PlayerCardId { get; set; }

	[JsonPropertyName("PlayerTitleID")]
	public Guid PlayerTitleId { get; set; }

	[JsonPropertyName("AccountLevel")]
	public int AccountLevel { get; set; }

	[JsonPropertyName("HideAccountLevel")]
	public bool HideAccountLevel { get; set; }
}
