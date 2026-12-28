using System.Collections.Generic;
using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x200069C")]
public class FetchScoreRequest : BaseRequest<FetchScoreRequest>
{
	[Token(Token = "0x4002511")]
	[FieldOffset(Offset = "0xC0")]
	private List<Player> _responseLeaderList;

	[Token(Token = "0x1700036F")]
	public List<Player> ResponseLeaderList
	{
		[Token(Token = "0x60025CA")]
		[Address(RVA = "0xA11818", Offset = "0xA11818", VA = "0xA11818")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025C9")]
	[Address(RVA = "0xA117C8", Offset = "0xA117C8", VA = "0xA117C8")]
	public FetchScoreRequest()
	{
	}

	[Token(Token = "0x60025CB")]
	[Address(RVA = "0xA11820", Offset = "0xA11820", VA = "0xA11820")]
	public void SetupRequest(string leaderboardId, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, bool topRange)
	{
	}

	[Token(Token = "0x60025CC")]
	[Address(RVA = "0xA119A0", Offset = "0xA119A0", VA = "0xA119A0", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
