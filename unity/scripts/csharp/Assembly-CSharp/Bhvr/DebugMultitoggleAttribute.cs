using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20005BC")]
public class DebugMultitoggleAttribute : Attribute
{
	[Token(Token = "0x400216C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	public string[] Values;

	[Token(Token = "0x600211E")]
	[Address(RVA = "0x191F5E8", Offset = "0x191F5E8", VA = "0x191F5E8")]
	public DebugMultitoggleAttribute(params string[] values)
	{
	}

	[Token(Token = "0x600211F")]
	[Address(RVA = "0x191F614", Offset = "0x191F614", VA = "0x191F614")]
	public DebugMultitoggleAttribute(Type enumType, [Optional] string insertFirst, [Optional] string insertLast)
	{
	}
}
