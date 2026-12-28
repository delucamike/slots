using Il2CppDummyDll;

namespace System.Runtime.Serialization;

[Token(Token = "0x2000949")]
[AttributeAttribute(Name = "AttributeUsageAttribute", RVA = "0x85A0A8", Offset = "0x85A0A8")]
public sealed class DataMemberAttribute : Attribute
{
	[Token(Token = "0x4002E76")]
	[FieldOffset(Offset = "0x10")]
	private bool is_required;

	[Token(Token = "0x4002E77")]
	[FieldOffset(Offset = "0x11")]
	private bool emit_default;

	[Token(Token = "0x4002E78")]
	[FieldOffset(Offset = "0x18")]
	private string name;

	[Token(Token = "0x4002E79")]
	[FieldOffset(Offset = "0x20")]
	private int order;

	[Token(Token = "0x17000784")]
	public bool EmitDefaultValue
	{
		[Token(Token = "0x6003BDC")]
		[Address(RVA = "0xA546C0", Offset = "0xA546C0", VA = "0xA546C0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003BDD")]
		[Address(RVA = "0xA546C8", Offset = "0xA546C8", VA = "0xA546C8")]
		set
		{
		}
	}

	[Token(Token = "0x17000785")]
	public bool IsRequired
	{
		[Token(Token = "0x6003BDE")]
		[Address(RVA = "0xA546D4", Offset = "0xA546D4", VA = "0xA546D4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003BDF")]
		[Address(RVA = "0xA546DC", Offset = "0xA546DC", VA = "0xA546DC")]
		set
		{
		}
	}

	[Token(Token = "0x17000786")]
	public string Name
	{
		[Token(Token = "0x6003BE0")]
		[Address(RVA = "0xA546E8", Offset = "0xA546E8", VA = "0xA546E8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003BE1")]
		[Address(RVA = "0xA546F0", Offset = "0xA546F0", VA = "0xA546F0")]
		set
		{
		}
	}

	[Token(Token = "0x17000787")]
	public int Order
	{
		[Token(Token = "0x6003BE2")]
		[Address(RVA = "0xA546F8", Offset = "0xA546F8", VA = "0xA546F8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003BE3")]
		[Address(RVA = "0xA54700", Offset = "0xA54700", VA = "0xA54700")]
		set
		{
		}
	}

	[Token(Token = "0x6003BDB")]
	[Address(RVA = "0xA546A8", Offset = "0xA546A8", VA = "0xA546A8")]
	public DataMemberAttribute()
	{
	}
}
