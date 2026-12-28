using System;
using Il2CppDummyDll;
using UnityEngine.UI;

namespace Bhvr;

[Token(Token = "0x20005BE")]
public class DebugTextInputAttribute : Attribute
{
	[Token(Token = "0x170002EB")]
	[field: Token(Token = "0x400216F")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844134", Offset = "0x844134")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x844134", Offset = "0x844134")]
	public InputField.ContentType Type
	{
		[Token(Token = "0x6002122")]
		[Address(RVA = "0x191F158", Offset = "0x191F158", VA = "0x191F158")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844170", Offset = "0x844170")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002123")]
		[Address(RVA = "0x1920AEC", Offset = "0x1920AEC", VA = "0x1920AEC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844180", Offset = "0x844180")]
		private set
		{
		}
	}

	[Token(Token = "0x6002121")]
	[Address(RVA = "0x19209F8", Offset = "0x19209F8", VA = "0x19209F8")]
	public DebugTextInputAttribute(Type t)
	{
	}
}
