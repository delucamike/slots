using Il2CppDummyDll;

[Token(Token = "0x200069F")]
public class PostScoreRequest : BaseRequest<PostScoreRequest>
{
	[Token(Token = "0x60025D4")]
	[Address(RVA = "0x98C74C", Offset = "0x98C74C", VA = "0x98C74C")]
	public PostScoreRequest()
	{
	}

	[Token(Token = "0x60025D5")]
	[Address(RVA = "0x98C79C", Offset = "0x98C79C", VA = "0x98C79C")]
	public void SetupRequest(string leaderboardName, int score)
	{
	}

	[Token(Token = "0x60025D6")]
	[Address(RVA = "0x98C974", Offset = "0x98C974", VA = "0x98C974", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
