using System;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x200000D")]
[AttributeAttribute(Name = "AttributeUsageAttribute", RVA = "0x81750C", Offset = "0x81750C")]
public sealed class fsForwardAttribute : Attribute
{
	[Token(Token = "0x4000012")]
	[FieldOffset(Offset = "0x10")]
	public string MemberName;

	[Token(Token = "0x6000031")]
	[Address(RVA = "0xD22F24", Offset = "0xD22F24", VA = "0xD22F24")]
	public fsForwardAttribute(string memberName)
	{
	}
}
