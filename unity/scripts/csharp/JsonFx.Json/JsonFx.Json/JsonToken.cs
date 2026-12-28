using Il2CppDummyDll;

namespace JsonFx.Json;

[Token(Token = "0x200000B")]
public enum JsonToken
{
	[Token(Token = "0x400000C")]
	End,
	[Token(Token = "0x400000D")]
	Undefined,
	[Token(Token = "0x400000E")]
	Null,
	[Token(Token = "0x400000F")]
	False,
	[Token(Token = "0x4000010")]
	True,
	[Token(Token = "0x4000011")]
	NaN,
	[Token(Token = "0x4000012")]
	PositiveInfinity,
	[Token(Token = "0x4000013")]
	NegativeInfinity,
	[Token(Token = "0x4000014")]
	Number,
	[Token(Token = "0x4000015")]
	String,
	[Token(Token = "0x4000016")]
	ArrayStart,
	[Token(Token = "0x4000017")]
	ArrayEnd,
	[Token(Token = "0x4000018")]
	ObjectStart,
	[Token(Token = "0x4000019")]
	ObjectEnd,
	[Token(Token = "0x400001A")]
	NameDelim,
	[Token(Token = "0x400001B")]
	ValueDelim,
	[Token(Token = "0x400001C")]
	UnquotedName
}
