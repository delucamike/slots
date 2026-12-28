using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006E1")]
public class Leaderboard
{
	[Token(Token = "0x4002577")]
	[FieldOffset(Offset = "0x10")]
	public LeaderboardEntry PlayerScore;

	[Token(Token = "0x4002578")]
	[FieldOffset(Offset = "0x18")]
	public List<LeaderboardEntry> Items;

	[Token(Token = "0x60026DB")]
	[Address(RVA = "0xAA90E8", Offset = "0xAA90E8", VA = "0xAA90E8")]
	public Leaderboard()
	{
	}
}
