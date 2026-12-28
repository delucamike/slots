using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200069D")]
public class FetchSingleLeaderboardRequest : BaseRequest<FetchSingleLeaderboardRequest>
{
	[Token(Token = "0x17000370")]
	public Dictionary<string, object> ResponseLeaderboard
	{
		[Token(Token = "0x60025CE")]
		[Address(RVA = "0xA11A5C", Offset = "0xA11A5C", VA = "0xA11A5C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025CD")]
	[Address(RVA = "0xA11A0C", Offset = "0xA11A0C", VA = "0xA11A0C")]
	public FetchSingleLeaderboardRequest()
	{
	}

	[Token(Token = "0x60025CF")]
	[Address(RVA = "0xA11A64", Offset = "0xA11A64", VA = "0xA11A64")]
	public void SetupRequest(string leaderboardId)
	{
	}

	[Token(Token = "0x60025D0")]
	[Address(RVA = "0xA11B64", Offset = "0xA11B64", VA = "0xA11B64", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
