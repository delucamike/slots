using System;
using Il2CppDummyDll;

[Token(Token = "0x20001FE")]
public class FreebiePackData
{
	[Token(Token = "0x4000AB7")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823E44", Offset = "0x823E44")]
	public string FreebieId;

	[Token(Token = "0x4000AB8")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823E7C", Offset = "0x823E7C")]
	public DateTime DateAdded;

	[Token(Token = "0x6000BA8")]
	[Address(RVA = "0xA14308", Offset = "0xA14308", VA = "0xA14308")]
	public FreebiePackData()
	{
	}
}
