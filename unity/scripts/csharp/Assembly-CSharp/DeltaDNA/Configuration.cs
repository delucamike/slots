using System;
using Il2CppDummyDll;

namespace DeltaDNA;

[Serializable]
[Token(Token = "0x2000808")]
[AttributeAttribute(Name = "XmlRootAttribute", RVA = "0x84DA08", Offset = "0x84DA08")]
public sealed class Configuration
{
	[Token(Token = "0x4002927")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "XmlElementAttribute", RVA = "0x84DA40", Offset = "0x84DA40")]
	public string environmentKeyDev;

	[Token(Token = "0x4002928")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "XmlElementAttribute", RVA = "0x84DA78", Offset = "0x84DA78")]
	public string environmentKeyLive;

	[Token(Token = "0x4002929")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "XmlElementAttribute", RVA = "0x84DAB0", Offset = "0x84DAB0")]
	public int environmentKey;

	[Token(Token = "0x400292A")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "XmlElementAttribute", RVA = "0x84DAE8", Offset = "0x84DAE8")]
	public string collectUrl;

	[Token(Token = "0x400292B")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "XmlElementAttribute", RVA = "0x84DB20", Offset = "0x84DB20")]
	public string engageUrl;

	[Token(Token = "0x400292C")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "XmlElementAttribute", RVA = "0x84DB58", Offset = "0x84DB58")]
	public string hashSecret;

	[Token(Token = "0x400292D")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "XmlElementAttribute", RVA = "0x84DB90", Offset = "0x84DB90")]
	public string clientVersion;

	[Token(Token = "0x400292E")]
	[FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "XmlElementAttribute", RVA = "0x84DBC8", Offset = "0x84DBC8")]
	public bool useApplicationVersion;

	[Token(Token = "0x6002F26")]
	[Address(RVA = "0xC74ABC", Offset = "0xC74ABC", VA = "0xC74ABC")]
	public Configuration()
	{
	}
}
