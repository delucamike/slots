using System;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20005B4")]
public class DebugFloatAttribute : Attribute
{
	[Token(Token = "0x4002167")]
	[FieldOffset(Offset = "0x10")]
	public float Min;

	[Token(Token = "0x4002168")]
	[FieldOffset(Offset = "0x14")]
	public float Max;

	[Token(Token = "0x6002115")]
	[Address(RVA = "0x191CF60", Offset = "0x191CF60", VA = "0x191CF60")]
	public DebugFloatAttribute(float min, float max)
	{
	}
}
