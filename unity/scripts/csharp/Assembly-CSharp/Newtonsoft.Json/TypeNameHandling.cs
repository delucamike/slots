using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json;

[Token(Token = "0x200094B")]
[Flags]
public enum TypeNameHandling
{
	[Token(Token = "0x4002E7C")]
	None = 0,
	[Token(Token = "0x4002E7D")]
	Objects = 1,
	[Token(Token = "0x4002E7E")]
	Arrays = 2,
	[Token(Token = "0x4002E7F")]
	Auto = 4,
	[Token(Token = "0x4002E80")]
	All = Objects | Arrays
}
