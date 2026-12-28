using Il2CppDummyDll;

[Token(Token = "0x2000683")]
public class UnlockAchievementRequest : BaseRequest<UnlockAchievementRequest>
{
	[Token(Token = "0x600256E")]
	[Address(RVA = "0x8EA45C", Offset = "0x8EA45C", VA = "0x8EA45C")]
	public UnlockAchievementRequest()
	{
	}

	[Token(Token = "0x600256F")]
	[Address(RVA = "0x8EA4AC", Offset = "0x8EA4AC", VA = "0x8EA4AC")]
	public void SetupRequest(string achievementId)
	{
	}

	[Token(Token = "0x6002570")]
	[Address(RVA = "0x8EA5AC", Offset = "0x8EA5AC", VA = "0x8EA5AC", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x6002571")]
	[Address(RVA = "0x8EA5B4", Offset = "0x8EA5B4", VA = "0x8EA5B4", Slot = "24")]
	protected override RequestResult OnFailed()
	{
		return default;
	}
}
