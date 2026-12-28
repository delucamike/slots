using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x200069B")]
public class FetchLeaderboardRequest : BaseRequest<FetchLeaderboardRequest>
{
	[Token(Token = "0x400250B")]
	[FieldOffset(Offset = "0xC0")]
	private Leaderboard _responseLeaderboard;

	[Token(Token = "0x400250D")]
	[FieldOffset(Offset = "0xD0")]
	public int PlayerBestScore;

	[Token(Token = "0x400250E")]
	[FieldOffset(Offset = "0xD4")]
	public bool IncludeCurrentPlayer;

	[Token(Token = "0x400250F")]
	[FieldOffset(Offset = "0xD5")]
	public bool SortAndRank;

	[Token(Token = "0x4002510")]
	[FieldOffset(Offset = "0xD8")]
	public int MaxEntries;

	[Token(Token = "0x1700036D")]
	[field: Token(Token = "0x400250C")]
	[field: FieldOffset(Offset = "0xC8")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846110", Offset = "0x846110")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x846110", Offset = "0x846110")]
	public string LeaderboardName
	{
		[Token(Token = "0x60025C4")]
		[Address(RVA = "0xA1087C", Offset = "0xA1087C", VA = "0xA1087C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84614C", Offset = "0x84614C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60025C5")]
		[Address(RVA = "0xA10884", Offset = "0xA10884", VA = "0xA10884")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84615C", Offset = "0x84615C")]
		set
		{
		}
	}

	[Token(Token = "0x1700036E")]
	public Leaderboard ResponseLeaderboard
	{
		[Token(Token = "0x60025C6")]
		[Address(RVA = "0xA1088C", Offset = "0xA1088C", VA = "0xA1088C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025C3")]
	[Address(RVA = "0xA10818", Offset = "0xA10818", VA = "0xA10818")]
	public FetchLeaderboardRequest()
	{
	}

	[Token(Token = "0x60025C7")]
	[Address(RVA = "0xA10894", Offset = "0xA10894", VA = "0xA10894")]
	public void SetupRequest(string leaderboardName, LeaderboardCollection whichCollection, int maxEntries = 10, bool includeCurrentPlayer = true, bool sortAndRank = true, int playerBestScore = 0)
	{
	}

	[Token(Token = "0x60025C8")]
	[Address(RVA = "0xA10AC0", Offset = "0xA10AC0", VA = "0xA10AC0", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
