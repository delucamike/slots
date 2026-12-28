using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000699")]
public class ClaimRewardForLeaderboardsOnExtensionsRequest : BaseRequest<ClaimRewardForLeaderboardsOnExtensionsRequest>
{
	[Token(Token = "0x1700036B")]
	public Dictionary<string, object> ResponseWithLeaderboards
	{
		[Token(Token = "0x60025BC")]
		[Address(RVA = "0xA6DD3C", Offset = "0xA6DD3C", VA = "0xA6DD3C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025BB")]
	[Address(RVA = "0xA6DCEC", Offset = "0xA6DCEC", VA = "0xA6DCEC")]
	public ClaimRewardForLeaderboardsOnExtensionsRequest()
	{
	}

	[Token(Token = "0x60025BD")]
	[Address(RVA = "0xA6DD44", Offset = "0xA6DD44", VA = "0xA6DD44")]
	public void SetupRequest()
	{
	}

	[Token(Token = "0x60025BE")]
	[Address(RVA = "0xA6DE48", Offset = "0xA6DE48", VA = "0xA6DE48", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
