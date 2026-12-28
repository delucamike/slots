using Il2CppDummyDll;

[Token(Token = "0x200032B")]
public static class TournamentsUtils
{
	[Token(Token = "0x40012E5")]
	private const int _kTournamentIdSubstringIndex = 0;

	[Token(Token = "0x40012E6")]
	private const int _kTournamentLeaderboardIdSubstringIndex = 1;

	[Token(Token = "0x40012E7")]
	private const int _kOldTournamentLeaderboardIdSubstringIndex = 3;

	[Token(Token = "0x40012E8")]
	private const int _kNumberOfCyclesSubstringIndex = 2;

	[Token(Token = "0x40012E9")]
	private const int _kNumberOfSubstringsInKrakenLeaderboardId = 3;

	[Token(Token = "0x60013F4")]
	[Address(RVA = "0x8CFBCC", Offset = "0x8CFBCC", VA = "0x8CFBCC")]
	public static string ConvertToFullLeaderboardId(string tournamentId, string tournamentLeaderboardId, int cycleNumber)
	{
		return null;
	}

	[Token(Token = "0x60013F5")]
	[Address(RVA = "0x8CFD30", Offset = "0x8CFD30", VA = "0x8CFD30")]
	public static string RemoveLeaderboardStartDateFromEventId(string tournamentEventId)
	{
		return null;
	}

	[Token(Token = "0x60013F6")]
	[Address(RVA = "0x8CEFB0", Offset = "0x8CEFB0", VA = "0x8CEFB0")]
	public static string RemoveLeaderboardRankIdFromFullId(string uniqueLeaderboardId)
	{
		return null;
	}

	[Token(Token = "0x60013F7")]
	[Address(RVA = "0x8CFED4", Offset = "0x8CFED4", VA = "0x8CFED4")]
	public static string GetTournamentEventIdFromFullLeaderboardId(string uniqueLeaderboardId)
	{
		return null;
	}

	[Token(Token = "0x60013F8")]
	[Address(RVA = "0x8D001C", Offset = "0x8D001C", VA = "0x8D001C")]
	public static string FormatFullLeaderboardIdForRequest(string fullLeaderboardId)
	{
		return null;
	}

	[Token(Token = "0x60013F9")]
	[Address(RVA = "0x8D0228", Offset = "0x8D0228", VA = "0x8D0228")]
	public static string TournamentPositionDefinitionToId(TournamentPositionsData.TournamentPositionDefinition positionObject)
	{
		return null;
	}
}
