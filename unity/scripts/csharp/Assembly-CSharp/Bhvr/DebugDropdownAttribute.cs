using System;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20005B7")]
public class DebugDropdownAttribute : Attribute
{
	[Token(Token = "0x400216B")]
	[FieldOffset(Offset = "0x10")]
	private object _fetcher;

	[Token(Token = "0x6002118")]
	[Address(RVA = "0x191AF5C", Offset = "0x191AF5C", VA = "0x191AF5C")]
	public DebugDropdownAttribute(Type fetcherType)
	{
	}

	[Token(Token = "0x6002119")]
	[Address(RVA = "0x191AF98", Offset = "0x191AF98", VA = "0x191AF98")]
	public InfoFetcher GetInfoFetcher()
	{
		return null;
	}
}
