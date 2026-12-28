using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006E4")]
public class MessagesList
{
	[Token(Token = "0x4002580")]
	[FieldOffset(Offset = "0x10")]
	public List<MessageData> Messages;

	[Token(Token = "0x4002581")]
	[FieldOffset(Offset = "0x18")]
	public Dictionary<string, object> NextPage;

	[Token(Token = "0x60026DE")]
	[Address(RVA = "0xAA93C0", Offset = "0xAA93C0", VA = "0xAA93C0")]
	public MessagesList()
	{
	}
}
