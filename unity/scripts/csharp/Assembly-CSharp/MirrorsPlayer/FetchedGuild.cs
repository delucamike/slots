using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006CE")]
public class FetchedGuild
{
	[Token(Token = "0x4002555")]
	[FieldOffset(Offset = "0x10")]
	public string Status;

	[Token(Token = "0x4002556")]
	[FieldOffset(Offset = "0x18")]
	public string CreationDate;

	[Token(Token = "0x4002557")]
	[FieldOffset(Offset = "0x20")]
	public string CustomData;

	[Token(Token = "0x60026B6")]
	[Address(RVA = "0xAA7884", Offset = "0xAA7884", VA = "0xAA7884")]
	public FetchedGuild()
	{
	}

	[Token(Token = "0x60026B7")]
	[Address(RVA = "0xAA7920", Offset = "0xAA7920", VA = "0xAA7920", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
