using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json.ObservableSupport;

[Token(Token = "0x200090F")]
public class PropertyChangingEventArgs : EventArgs
{
	[Token(Token = "0x170006F1")]
	[field: Token(Token = "0x4002D6D")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x857324", Offset = "0x857324")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x857324", Offset = "0x857324")]
	public virtual string PropertyName
	{
		[Token(Token = "0x6003984")]
		[Address(RVA = "0xDF8EF4", Offset = "0xDF8EF4", VA = "0xDF8EF4", Slot = "4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x857360", Offset = "0x857360")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003985")]
		[Address(RVA = "0xDF8EFC", Offset = "0xDF8EFC", VA = "0xDF8EFC", Slot = "5")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x857370", Offset = "0x857370")]
		set
		{
		}
	}

	[Token(Token = "0x6003983")]
	[Address(RVA = "0xDF8E6C", Offset = "0xDF8E6C", VA = "0xDF8E6C")]
	public PropertyChangingEventArgs(string propertyName)
	{
	}
}
