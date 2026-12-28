using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json;

[Token(Token = "0x20008D4")]
[Flags]
public enum DefaultValueHandling
{
	[Token(Token = "0x4002C6E")]
	Include = 0,
	[Token(Token = "0x4002C6F")]
	Ignore = 1,
	[Token(Token = "0x4002C70")]
	Populate = 2,
	[Token(Token = "0x4002C71")]
	IgnoreAndPopulate = Ignore | Populate
}
