using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006E6")]
public class PlayerAchievement
{
	[Token(Token = "0x4002585")]
	[FieldOffset(Offset = "0x10")]
	public string Id;

	[Token(Token = "0x4002586")]
	[FieldOffset(Offset = "0x18")]
	public Achievement Achievement;

	[Token(Token = "0x4002587")]
	[FieldOffset(Offset = "0x20")]
	public int CurrentSteps;

	[Token(Token = "0x60026E0")]
	[Address(RVA = "0xAA94D0", Offset = "0xAA94D0", VA = "0xAA94D0")]
	public PlayerAchievement()
	{
	}

	[Token(Token = "0x60026E1")]
	[Address(RVA = "0xAA956C", Offset = "0xAA956C", VA = "0xAA956C")]
	public PlayerAchievement(Achievement achievement, int currentSteps)
	{
	}
}
