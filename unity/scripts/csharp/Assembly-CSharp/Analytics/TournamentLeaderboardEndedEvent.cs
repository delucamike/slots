using System;
using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200058B")]
public class TournamentLeaderboardEndedEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4002035")]
	[FieldOffset(Offset = "0x10")]
	public string TournamentLeaderboardId;

	[Token(Token = "0x4002036")]
	[FieldOffset(Offset = "0x18")]
	public string SlotId;

	[Token(Token = "0x4002037")]
	[FieldOffset(Offset = "0x20")]
	public int TournamentRank;

	[Token(Token = "0x4002038")]
	[FieldOffset(Offset = "0x24")]
	public int NumberOfSpins;

	[Token(Token = "0x4002039")]
	[FieldOffset(Offset = "0x28")]
	public long CreditsWon;

	[Token(Token = "0x400203A")]
	[FieldOffset(Offset = "0x30")]
	public long CreditsSpent;

	[Token(Token = "0x400203B")]
	[FieldOffset(Offset = "0x38")]
	public int LeaderboardPosition;

	[Token(Token = "0x400203C")]
	[FieldOffset(Offset = "0x40")]
	public long PrizePool;

	[Token(Token = "0x400203D")]
	[FieldOffset(Offset = "0x48")]
	public long Score;

	[Token(Token = "0x400203E")]
	[FieldOffset(Offset = "0x50")]
	public int NumberOfPlayers;

	[Token(Token = "0x400203F")]
	[FieldOffset(Offset = "0x58")]
	public long RewardAmount;

	[Token(Token = "0x4002040")]
	[FieldOffset(Offset = "0x60")]
	public DateTime TournamentLeaderboardStartDate;

	[Token(Token = "0x4002041")]
	[FieldOffset(Offset = "0x70")]
	public DateTime TournamentLeaderboardEndDate;

	[Token(Token = "0x4002042")]
	[FieldOffset(Offset = "0x80")]
	public bool HasCompletedLeaderboard;

	[Token(Token = "0x6002095")]
	[Address(RVA = "0x18CF268", Offset = "0x18CF268", VA = "0x18CF268")]
	public TournamentLeaderboardEndedEvent(string leaderboardId, int numberOfSpins, long creditsWon, long amountSpent, int position, long prizePool, long score, int numberOfPlayers, long reward, DateTime startTime, DateTime endTime, bool hasCompletedCycle)
	{
	}
}
