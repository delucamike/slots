using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006CB")]
public class Friend
{
	[Token(Token = "0x400254E")]
	[FieldOffset(Offset = "0x10")]
	public string Id;

	[Token(Token = "0x400254F")]
	[FieldOffset(Offset = "0x18")]
	public string Name;

	[Token(Token = "0x4002550")]
	[FieldOffset(Offset = "0x20")]
	public string AvatarImageUrl;

	[Token(Token = "0x4002551")]
	[FieldOffset(Offset = "0x28")]
	public List<State> States;

	[Token(Token = "0x4002552")]
	[FieldOffset(Offset = "0x30")]
	public List<Provider> Providers;

	[Token(Token = "0x60026B0")]
	[Address(RVA = "0xAA806C", Offset = "0xAA806C", VA = "0xAA806C")]
	public Friend()
	{
	}

	[Token(Token = "0x60026B1")]
	[Address(RVA = "0xAA8158", Offset = "0xAA8158", VA = "0xAA8158")]
	public State GetState(string stateName)
	{
		return null;
	}
}
