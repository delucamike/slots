using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006CD")]
public class FriendsList
{
	[Token(Token = "0x4002554")]
	[FieldOffset(Offset = "0x10")]
	public List<Friend> Result;

	[Token(Token = "0x60026B5")]
	[Address(RVA = "0xAA82B8", Offset = "0xAA82B8", VA = "0xAA82B8")]
	public FriendsList()
	{
	}
}
