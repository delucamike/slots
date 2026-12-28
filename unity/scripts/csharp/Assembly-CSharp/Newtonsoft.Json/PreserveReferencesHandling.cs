using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json;

[Token(Token = "0x2000911")]
[Flags]
public enum PreserveReferencesHandling
{
	[Token(Token = "0x4002D6F")]
	None = 0,
	[Token(Token = "0x4002D70")]
	Objects = 1,
	[Token(Token = "0x4002D71")]
	Arrays = 2,
	[Token(Token = "0x4002D72")]
	All = Objects | Arrays
}
