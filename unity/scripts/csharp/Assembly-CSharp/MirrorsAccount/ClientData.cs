using Il2CppDummyDll;

namespace MirrorsAccount;

[Token(Token = "0x2000625")]
public class ClientData
{
	[Token(Token = "0x40023AA")]
	[FieldOffset(Offset = "0x10")]
	public string CatalogId;

	[Token(Token = "0x40023AB")]
	[FieldOffset(Offset = "0x18")]
	public string AchievementId;

	[Token(Token = "0x40023AC")]
	[FieldOffset(Offset = "0x20")]
	public string RetentionRewardId;

	[Token(Token = "0x40023AD")]
	[FieldOffset(Offset = "0x28")]
	public string ScenarioId;

	[Token(Token = "0x40023AE")]
	[FieldOffset(Offset = "0x30")]
	public string LootTableId;

	[Token(Token = "0x40023AF")]
	[FieldOffset(Offset = "0x38")]
	public string LeaderboardId;

	[Token(Token = "0x40023B0")]
	[FieldOffset(Offset = "0x40")]
	public string HappyHourId;

	[Token(Token = "0x40023B1")]
	[FieldOffset(Offset = "0x48")]
	public string CurrencyId;

	[Token(Token = "0x40023B2")]
	[FieldOffset(Offset = "0x50")]
	public string ConsentId;

	[Token(Token = "0x40023B3")]
	[FieldOffset(Offset = "0x58")]
	public string GameContentId;

	[Token(Token = "0x6002350")]
	[Address(RVA = "0x18B7668", Offset = "0x18B7668", VA = "0x18B7668")]
	public ClientData()
	{
	}
}
