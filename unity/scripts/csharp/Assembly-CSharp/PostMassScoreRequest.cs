using Il2CppDummyDll;

[Token(Token = "0x200069E")]
public class PostMassScoreRequest : BaseRequest<PostMassScoreRequest>
{
	[Token(Token = "0x60025D1")]
	[Address(RVA = "0x98BE78", Offset = "0x98BE78", VA = "0x98BE78")]
	public PostMassScoreRequest()
	{
	}

	[Token(Token = "0x60025D2")]
	[Address(RVA = "0x98BEC8", Offset = "0x98BEC8", VA = "0x98BEC8")]
	public void SetupRequest(string[] leaderboardName, int[] score)
	{
	}

	[Token(Token = "0x60025D3")]
	[Address(RVA = "0x98C48C", Offset = "0x98C48C", VA = "0x98C48C", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
