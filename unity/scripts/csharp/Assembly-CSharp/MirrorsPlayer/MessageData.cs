using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006E3")]
public class MessageData
{
	[Token(Token = "0x400257A")]
	[FieldOffset(Offset = "0x10")]
	public bool Read;

	[Token(Token = "0x400257B")]
	[FieldOffset(Offset = "0x18")]
	public Dictionary<string, object> Message;

	[Token(Token = "0x400257C")]
	[FieldOffset(Offset = "0x20")]
	public long Received;

	[Token(Token = "0x400257D")]
	[FieldOffset(Offset = "0x28")]
	public string Origin;

	[Token(Token = "0x400257E")]
	[FieldOffset(Offset = "0x30")]
	public string Tag;

	[Token(Token = "0x400257F")]
	[FieldOffset(Offset = "0x38")]
	public string PlayerId;

	[Token(Token = "0x60026DD")]
	[Address(RVA = "0xAA92F0", Offset = "0xAA92F0", VA = "0xAA92F0")]
	public MessageData()
	{
	}
}
