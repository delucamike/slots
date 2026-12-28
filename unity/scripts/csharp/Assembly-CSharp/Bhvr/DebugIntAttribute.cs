using System;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20005B5")]
public class DebugIntAttribute : Attribute
{
	[Token(Token = "0x4002169")]
	[FieldOffset(Offset = "0x10")]
	public int Min;

	[Token(Token = "0x400216A")]
	[FieldOffset(Offset = "0x14")]
	public int Max;

	[Token(Token = "0x6002116")]
	[Address(RVA = "0x191CFA0", Offset = "0x191CFA0", VA = "0x191CFA0")]
	public DebugIntAttribute(int min, int max)
	{
	}
}
