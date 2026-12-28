using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006F1")]
public class Subscriber
{
	[Token(Token = "0x40025BE")]
	[FieldOffset(Offset = "0x10")]
	public string Id;

	[Token(Token = "0x40025BF")]
	[FieldOffset(Offset = "0x18")]
	public string Proto;

	[Token(Token = "0x40025C0")]
	[FieldOffset(Offset = "0x20")]
	public string Token;

	[Token(Token = "0x40025C1")]
	[FieldOffset(Offset = "0x28")]
	public string SubscriberId;

	[Token(Token = "0x40025C2")]
	[FieldOffset(Offset = "0x30")]
	public string Lang;

	[Token(Token = "0x40025C3")]
	[FieldOffset(Offset = "0x38")]
	public int Badge;

	[Token(Token = "0x6002726")]
	[Address(RVA = "0xAAA964", Offset = "0xAAA964", VA = "0xAAA964")]
	public Subscriber()
	{
	}
}
