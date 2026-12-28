using Il2CppDummyDll;

namespace System.Runtime.Serialization;

[Token(Token = "0x2000948")]
[AttributeAttribute(Name = "AttributeUsageAttribute", RVA = "0x85A000", Offset = "0x85A000")]
public sealed class DataContractAttribute : Attribute
{
	[Token(Token = "0x4002E73")]
	[FieldOffset(Offset = "0x10")]
	private string name;

	[Token(Token = "0x4002E74")]
	[FieldOffset(Offset = "0x18")]
	private string ns;

	[Token(Token = "0x17000781")]
	public string Name
	{
		[Token(Token = "0x6003BD5")]
		[Address(RVA = "0xA54674", Offset = "0xA54674", VA = "0xA54674")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003BD6")]
		[Address(RVA = "0xA5467C", Offset = "0xA5467C", VA = "0xA5467C")]
		set
		{
		}
	}

	[Token(Token = "0x17000782")]
	public string Namespace
	{
		[Token(Token = "0x6003BD7")]
		[Address(RVA = "0xA54684", Offset = "0xA54684", VA = "0xA54684")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003BD8")]
		[Address(RVA = "0xA5468C", Offset = "0xA5468C", VA = "0xA5468C")]
		set
		{
		}
	}

	[Token(Token = "0x17000783")]
	[field: Token(Token = "0x4002E75")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A04C", Offset = "0x85A04C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85A04C", Offset = "0x85A04C")]
	public bool IsReference
	{
		[Token(Token = "0x6003BD9")]
		[Address(RVA = "0xA54694", Offset = "0xA54694", VA = "0xA54694")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A088", Offset = "0x85A088")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003BDA")]
		[Address(RVA = "0xA5469C", Offset = "0xA5469C", VA = "0xA5469C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A098", Offset = "0x85A098")]
		set
		{
		}
	}

	[Token(Token = "0x6003BD4")]
	[Address(RVA = "0xA5466C", Offset = "0xA5466C", VA = "0xA5466C")]
	public DataContractAttribute()
	{
	}
}
