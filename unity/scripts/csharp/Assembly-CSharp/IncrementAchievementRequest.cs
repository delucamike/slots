using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x200067F")]
public class IncrementAchievementRequest : BaseRequest<IncrementAchievementRequest>
{
	[Token(Token = "0x40024F5")]
	[FieldOffset(Offset = "0xC0")]
	private PlayerAchievement _requestAchievement;

	[Token(Token = "0x40024F6")]
	[FieldOffset(Offset = "0xC8")]
	private PlayerAchievementStep _responseAchievementStep;

	[Token(Token = "0x17000356")]
	public PlayerAchievement RequestAchievement
	{
		[Token(Token = "0x600255E")]
		[Address(RVA = "0x8FA9E4", Offset = "0x8FA9E4", VA = "0x8FA9E4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000357")]
	public PlayerAchievementStep ResponseAchievementStep
	{
		[Token(Token = "0x600255F")]
		[Address(RVA = "0x8FA9EC", Offset = "0x8FA9EC", VA = "0x8FA9EC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600255D")]
	[Address(RVA = "0x8FA994", Offset = "0x8FA994", VA = "0x8FA994")]
	public IncrementAchievementRequest()
	{
	}

	[Token(Token = "0x6002560")]
	[Address(RVA = "0x8FA9F4", Offset = "0x8FA9F4", VA = "0x8FA9F4")]
	public void SetupRequest(PlayerAchievement achievement, int stepsToIncrement)
	{
	}

	[Token(Token = "0x6002561")]
	[Address(RVA = "0x8FAB6C", Offset = "0x8FAB6C", VA = "0x8FAB6C", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
