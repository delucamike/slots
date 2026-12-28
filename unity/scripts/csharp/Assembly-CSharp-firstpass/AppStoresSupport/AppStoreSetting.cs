using System;
using Il2CppDummyDll;

namespace AppStoresSupport;

[Serializable]
[Token(Token = "0x200007B")]
public class AppStoreSetting
{
	[Token(Token = "0x40001C2")]
	[FieldOffset(Offset = "0x10")]
	public string AppID;

	[Token(Token = "0x40001C3")]
	[FieldOffset(Offset = "0x18")]
	public string AppKey;

	[Token(Token = "0x40001C4")]
	[FieldOffset(Offset = "0x20")]
	public bool IsTestMode;

	[Token(Token = "0x6000318")]
	[Address(RVA = "0xD1C548", Offset = "0xD1C548", VA = "0xD1C548")]
	public AppStoreSetting()
	{
	}
}
