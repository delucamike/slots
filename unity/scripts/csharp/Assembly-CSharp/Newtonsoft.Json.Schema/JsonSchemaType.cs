using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Schema;

[Token(Token = "0x200091F")]
[Flags]
public enum JsonSchemaType
{
	[Token(Token = "0x4002DEB")]
	None = 0,
	[Token(Token = "0x4002DEC")]
	String = 1,
	[Token(Token = "0x4002DED")]
	Float = 2,
	[Token(Token = "0x4002DEE")]
	Integer = 4,
	[Token(Token = "0x4002DEF")]
	Boolean = 8,
	[Token(Token = "0x4002DF0")]
	Object = 0x10,
	[Token(Token = "0x4002DF1")]
	Array = 0x20,
	[Token(Token = "0x4002DF2")]
	Null = 0x40,
	[Token(Token = "0x4002DF3")]
	Any = String | Float | Integer | Boolean | Object | Array | Null
}
