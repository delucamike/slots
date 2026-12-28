using Il2CppDummyDll;

namespace Newtonsoft.Json;

[Token(Token = "0x20008DE")]
[Attribute(Name = "AttributeUsageAttribute", RVA = "0x855EA0", Offset = "0x855EA0")]
public sealed class JsonObjectAttribute : JsonContainerAttribute
{
	[Token(Token = "0x4002C80")]
	[FieldOffset(Offset = "0x2C")]
	private MemberSerialization _memberSerialization;

	[Token(Token = "0x17000663")]
	public MemberSerialization MemberSerialization
	{
		[Token(Token = "0x6003632")]
		[Address(RVA = "0xE89144", Offset = "0xE89144", VA = "0xE89144")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003633")]
		[Address(RVA = "0xE89110", Offset = "0xE89110", VA = "0xE89110")]
		set
		{
		}
	}

	[Token(Token = "0x600362F")]
	[Address(RVA = "0xE890DC", Offset = "0xE890DC", VA = "0xE890DC")]
	public JsonObjectAttribute()
	{
	}

	[Token(Token = "0x6003630")]
	[Address(RVA = "0xE890E4", Offset = "0xE890E4", VA = "0xE890E4")]
	public JsonObjectAttribute(MemberSerialization memberSerialization)
	{
	}

	[Token(Token = "0x6003631")]
	[Address(RVA = "0xE89118", Offset = "0xE89118", VA = "0xE89118")]
	public JsonObjectAttribute(string id)
	{
	}
}
