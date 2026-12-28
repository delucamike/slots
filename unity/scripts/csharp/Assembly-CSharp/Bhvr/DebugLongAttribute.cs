using System;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20005BD")]
public class DebugLongAttribute : Attribute
{
	[Token(Token = "0x400216D")]
	[FieldOffset(Offset = "0x10")]
	public long Min;

	[Token(Token = "0x400216E")]
	[FieldOffset(Offset = "0x18")]
	public long Max;

	[Token(Token = "0x6002120")]
	[Address(RVA = "0x191CFD8", Offset = "0x191CFD8", VA = "0x191CFD8")]
	public DebugLongAttribute(long min, long max)
	{
	}
}
