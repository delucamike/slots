using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200069A")]
public class FetchAllLeaderboardsRequest : BaseRequest<FetchAllLeaderboardsRequest>
{
	[Token(Token = "0x1700036C")]
	public Dictionary<string, object> ResponseLeaderboardsList
	{
		[Token(Token = "0x60025C0")]
		[Address(RVA = "0xA0F080", Offset = "0xA0F080", VA = "0xA0F080")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025BF")]
	[Address(RVA = "0xA0F030", Offset = "0xA0F030", VA = "0xA0F030")]
	public FetchAllLeaderboardsRequest()
	{
	}

	[Token(Token = "0x60025C1")]
	[Address(RVA = "0xA0F088", Offset = "0xA0F088", VA = "0xA0F088")]
	public void SetupRequest()
	{
	}

	[Token(Token = "0x60025C2")]
	[Address(RVA = "0xA0F1A4", Offset = "0xA0F1A4", VA = "0xA0F1A4", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
