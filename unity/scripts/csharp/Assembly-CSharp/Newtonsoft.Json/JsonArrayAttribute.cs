using Il2CppDummyDll;

namespace Newtonsoft.Json;

[Token(Token = "0x20008D6")]
[Attribute(Name = "AttributeUsageAttribute", RVA = "0x855C20", Offset = "0x855C20")]
public sealed class JsonArrayAttribute : JsonContainerAttribute
{
	[Token(Token = "0x4002C72")]
	[FieldOffset(Offset = "0x2A")]
	private bool _allowNullItems;

	[Token(Token = "0x1700065B")]
	public bool AllowNullItems
	{
		[Token(Token = "0x60035DA")]
		[Address(RVA = "0xE84A3C", Offset = "0xE84A3C", VA = "0xE84A3C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60035DB")]
		[Address(RVA = "0xE84A44", Offset = "0xE84A44", VA = "0xE84A44")]
		set
		{
		}
	}

	[Token(Token = "0x60035D7")]
	[Address(RVA = "0xE849A4", Offset = "0xE849A4", VA = "0xE849A4")]
	public JsonArrayAttribute()
	{
	}

	[Token(Token = "0x60035D8")]
	[Address(RVA = "0xE849B4", Offset = "0xE849B4", VA = "0xE849B4")]
	public JsonArrayAttribute(bool allowNullItems)
	{
	}

	[Token(Token = "0x60035D9")]
	[Address(RVA = "0xE849E4", Offset = "0xE849E4", VA = "0xE849E4")]
	public JsonArrayAttribute(string id)
	{
	}
}
