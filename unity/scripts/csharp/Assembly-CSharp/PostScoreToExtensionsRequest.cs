using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20006A0")]
public class PostScoreToExtensionsRequest : BaseRequest<PostScoreToExtensionsRequest>
{
	[Token(Token = "0x17000371")]
	public Dictionary<string, object> ResponseWithCurrentScores
	{
		[Token(Token = "0x60025D8")]
		[Address(RVA = "0x98C9CC", Offset = "0x98C9CC", VA = "0x98C9CC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025D7")]
	[Address(RVA = "0x98C97C", Offset = "0x98C97C", VA = "0x98C97C")]
	public PostScoreToExtensionsRequest()
	{
	}

	[Token(Token = "0x60025D9")]
	[Address(RVA = "0x98C9D4", Offset = "0x98C9D4", VA = "0x98C9D4")]
	public void SetupRequest(string leaderboardName, long score, long spent)
	{
	}

	[Token(Token = "0x60025DA")]
	[Address(RVA = "0x98CBDC", Offset = "0x98CBDC", VA = "0x98CBDC", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
