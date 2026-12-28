using System;
using Il2CppDummyDll;

[Token(Token = "0x2000140")]
public class SerializedStringAsIdAttribute : Attribute
{
	[Token(Token = "0x170000AC")]
	[field: Token(Token = "0x4000583")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E758", Offset = "0x81E758")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81E758", Offset = "0x81E758")]
	public string Prefix
	{
		[Token(Token = "0x6000631")]
		[Address(RVA = "0x97664C", Offset = "0x97664C", VA = "0x97664C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E7D0", Offset = "0x81E7D0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000632")]
		[Address(RVA = "0x97663C", Offset = "0x97663C", VA = "0x97663C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E7E0", Offset = "0x81E7E0")]
		private set
		{
		}
	}

	[Token(Token = "0x170000AD")]
	[field: Token(Token = "0x4000584")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E794", Offset = "0x81E794")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81E794", Offset = "0x81E794")]
	public int NullValue
	{
		[Token(Token = "0x6000633")]
		[Address(RVA = "0x976654", Offset = "0x976654", VA = "0x976654")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E7F0", Offset = "0x81E7F0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000634")]
		[Address(RVA = "0x976644", Offset = "0x976644", VA = "0x976644")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E800", Offset = "0x81E800")]
		private set
		{
		}
	}

	[Token(Token = "0x6000630")]
	[Address(RVA = "0x976600", Offset = "0x976600", VA = "0x976600")]
	public SerializedStringAsIdAttribute(string prefix, int nullValue = -1)
	{
	}
}
