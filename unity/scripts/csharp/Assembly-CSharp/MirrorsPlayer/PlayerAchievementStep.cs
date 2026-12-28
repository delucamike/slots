using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006E7")]
public class PlayerAchievementStep
{
	[Token(Token = "0x4002588")]
	[FieldOffset(Offset = "0x10")]
	public int CurrentSteps;

	[Token(Token = "0x4002589")]
	[FieldOffset(Offset = "0x14")]
	public bool NewlyUnlocked;

	[Token(Token = "0x60026E2")]
	[Address(RVA = "0xAA95A8", Offset = "0xAA95A8", VA = "0xAA95A8")]
	public PlayerAchievementStep()
	{
	}
}
