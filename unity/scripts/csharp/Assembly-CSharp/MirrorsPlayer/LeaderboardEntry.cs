using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006E0")]
public class LeaderboardEntry
{
	[Token(Token = "0x4002571")]
	[FieldOffset(Offset = "0x10")]
	public Player Player;

	[Token(Token = "0x4002572")]
	[FieldOffset(Offset = "0x18")]
	public int Value;

	[Token(Token = "0x4002573")]
	[FieldOffset(Offset = "0x1C")]
	public int Rank;

	[Token(Token = "0x4002574")]
	[FieldOffset(Offset = "0x20")]
	public string Id;

	[Token(Token = "0x4002575")]
	[FieldOffset(Offset = "0x28")]
	public string TimeSpan;

	[Token(Token = "0x4002576")]
	[FieldOffset(Offset = "0x30")]
	public string WriteTimestampMillis;

	[Token(Token = "0x60026D6")]
	[Address(RVA = "0xAA9160", Offset = "0xAA9160", VA = "0xAA9160")]
	public LeaderboardEntry()
	{
	}

	[Token(Token = "0x60026D7")]
	[Address(RVA = "0xAA9200", Offset = "0xAA9200", VA = "0xAA9200")]
	public static LeaderboardEntry FromJson(string json)
	{
		return null;
	}

	[Token(Token = "0x60026D8")]
	[Address(RVA = "0xAA9274", Offset = "0xAA9274", VA = "0xAA9274")]
	public string ToJson()
	{
		return null;
	}

	[Token(Token = "0x60026D9")]
	[Address(RVA = "0xAA927C", Offset = "0xAA927C", VA = "0xAA927C")]
	public static string ToJson(LeaderboardEntry lb)
	{
		return null;
	}

	[Token(Token = "0x60026DA")]
	[Address(RVA = "0xAA92E8", Offset = "0xAA92E8", VA = "0xAA92E8", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
