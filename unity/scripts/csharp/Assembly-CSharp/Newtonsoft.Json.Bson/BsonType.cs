using Il2CppDummyDll;

namespace Newtonsoft.Json.Bson;

[Token(Token = "0x20008BF")]
internal enum BsonType : sbyte
{
	[Token(Token = "0x4002C36")]
	Number = 1,
	[Token(Token = "0x4002C37")]
	String = 2,
	[Token(Token = "0x4002C38")]
	Object = 3,
	[Token(Token = "0x4002C39")]
	Array = 4,
	[Token(Token = "0x4002C3A")]
	Binary = 5,
	[Token(Token = "0x4002C3B")]
	Undefined = 6,
	[Token(Token = "0x4002C3C")]
	Oid = 7,
	[Token(Token = "0x4002C3D")]
	Boolean = 8,
	[Token(Token = "0x4002C3E")]
	Date = 9,
	[Token(Token = "0x4002C3F")]
	Null = 10,
	[Token(Token = "0x4002C40")]
	Regex = 11,
	[Token(Token = "0x4002C41")]
	Reference = 12,
	[Token(Token = "0x4002C42")]
	Code = 13,
	[Token(Token = "0x4002C43")]
	Symbol = 14,
	[Token(Token = "0x4002C44")]
	CodeWScope = 15,
	[Token(Token = "0x4002C45")]
	Integer = 16,
	[Token(Token = "0x4002C46")]
	TimeStamp = 17,
	[Token(Token = "0x4002C47")]
	Long = 18,
	[Token(Token = "0x4002C48")]
	MinKey = -1,
	[Token(Token = "0x4002C49")]
	MaxKey = 127
}
