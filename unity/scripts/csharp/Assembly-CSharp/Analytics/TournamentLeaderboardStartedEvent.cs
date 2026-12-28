using System;
using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200058A")]
public class TournamentLeaderboardStartedEvent : BaseAnalyticEvent
{
	[Token(Token = "0x400202D")]
	[FieldOffset(Offset = "0x10")]
	public string TournamentLeaderboardId;

	[Token(Token = "0x400202E")]
	[FieldOffset(Offset = "0x18")]
	public string LeaderboardRoomId;

	[Token(Token = "0x400202F")]
	[FieldOffset(Offset = "0x20")]
	public int TournamentRank;

	[Token(Token = "0x4002030")]
	[FieldOffset(Offset = "0x24")]
	public int LeaderboardPosition;

	[Token(Token = "0x4002031")]
	[FieldOffset(Offset = "0x28")]
	public int NumberOfPlayers;

	[Token(Token = "0x4002032")]
	[FieldOffset(Offset = "0x30")]
	public long PrizePool;

	[Token(Token = "0x4002033")]
	[FieldOffset(Offset = "0x38")]
	public DateTime TournamentLeaderboardStartDate;

	[Token(Token = "0x4002034")]
	[FieldOffset(Offset = "0x48")]
	public DateTime TournamentLeaderboardEndDate;

	[Token(Token = "0x6002094")]
	[Address(RVA = "0x18CF494", Offset = "0x18CF494", VA = "0x18CF494")]
	public TournamentLeaderboardStartedEvent(string leaderboardId, string roomId, int position, long prizePool, int numberOfPlayers, DateTime startTime, DateTime endTime)
	{
	}
}
