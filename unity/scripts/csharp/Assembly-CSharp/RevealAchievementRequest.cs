using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x2000680")]
public class RevealAchievementRequest : BaseRequest<RevealAchievementRequest>
{
	[Token(Token = "0x2000681")]
	public class AchievementRevealResponse
	{
		[Token(Token = "0x40024F9")]
		[FieldOffset(Offset = "0x10")]
		public string CurrentState;

		[Token(Token = "0x6002568")]
		[Address(RVA = "0xA2D554", Offset = "0xA2D554", VA = "0xA2D554")]
		public AchievementRevealResponse()
		{
		}
	}

	[Token(Token = "0x40024F7")]
	[FieldOffset(Offset = "0xC0")]
	private PlayerAchievement _requestAchievement;

	[Token(Token = "0x40024F8")]
	[FieldOffset(Offset = "0xC8")]
	private AchievementRevealResponse _responseReveal;

	[Token(Token = "0x17000358")]
	public PlayerAchievement RequestAchievement
	{
		[Token(Token = "0x6002563")]
		[Address(RVA = "0xA2D380", Offset = "0xA2D380", VA = "0xA2D380")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000359")]
	public AchievementRevealResponse ResponseReveal
	{
		[Token(Token = "0x6002564")]
		[Address(RVA = "0xA2D388", Offset = "0xA2D388", VA = "0xA2D388")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002562")]
	[Address(RVA = "0xA2D330", Offset = "0xA2D330", VA = "0xA2D330")]
	public RevealAchievementRequest()
	{
	}

	[Token(Token = "0x6002565")]
	[Address(RVA = "0xA2D390", Offset = "0xA2D390", VA = "0xA2D390")]
	public void SetupRequest(PlayerAchievement achievement)
	{
	}

	[Token(Token = "0x6002566")]
	[Address(RVA = "0xA2D4A4", Offset = "0xA2D4A4", VA = "0xA2D4A4", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x6002567")]
	[Address(RVA = "0xA2D54C", Offset = "0xA2D54C", VA = "0xA2D54C", Slot = "24")]
	protected override RequestResult OnFailed()
	{
		return default;
	}
}
