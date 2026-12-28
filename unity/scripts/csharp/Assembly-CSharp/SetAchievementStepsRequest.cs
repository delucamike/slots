using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x2000682")]
public class SetAchievementStepsRequest : BaseRequest<SetAchievementStepsRequest>
{
	[Token(Token = "0x40024FA")]
	[FieldOffset(Offset = "0xC0")]
	private PlayerAchievement _requestAchievement;

	[Token(Token = "0x40024FB")]
	[FieldOffset(Offset = "0xC8")]
	private PlayerAchievementStep _responseAchievementStep;

	[Token(Token = "0x1700035A")]
	public PlayerAchievement RequestAchievement
	{
		[Token(Token = "0x600256A")]
		[Address(RVA = "0x97DBBC", Offset = "0x97DBBC", VA = "0x97DBBC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700035B")]
	public PlayerAchievementStep ResponseAchievementStep
	{
		[Token(Token = "0x600256B")]
		[Address(RVA = "0x97DBC4", Offset = "0x97DBC4", VA = "0x97DBC4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002569")]
	[Address(RVA = "0x97DB6C", Offset = "0x97DB6C", VA = "0x97DB6C")]
	public SetAchievementStepsRequest()
	{
	}

	[Token(Token = "0x600256C")]
	[Address(RVA = "0x97DBCC", Offset = "0x97DBCC", VA = "0x97DBCC")]
	public void SetupRequest(PlayerAchievement achievement, int steps)
	{
	}

	[Token(Token = "0x600256D")]
	[Address(RVA = "0x97DD44", Offset = "0x97DD44", VA = "0x97DD44", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
