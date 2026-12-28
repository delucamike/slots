using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006CA")]
public class Achievement
{
	[Token(Token = "0x400254A")]
	[FieldOffset(Offset = "0x10")]
	public string Id;

	[Token(Token = "0x400254B")]
	[FieldOffset(Offset = "0x18")]
	public string Name;

	[Token(Token = "0x400254C")]
	[FieldOffset(Offset = "0x20")]
	public string Description;

	[Token(Token = "0x400254D")]
	[FieldOffset(Offset = "0x28")]
	public int TotalSteps;

	[Token(Token = "0x60026AE")]
	[Address(RVA = "0xAA7588", Offset = "0xAA7588", VA = "0xAA7588")]
	public Achievement()
	{
	}

	[Token(Token = "0x60026AF")]
	[Address(RVA = "0xAA7628", Offset = "0xAA7628", VA = "0xAA7628")]
	public Achievement(string id, string name)
	{
	}
}
