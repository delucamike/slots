using System.Globalization;
using Il2CppDummyDll;

namespace RestSharp.Deserializers;

[Token(Token = "0x200002C")]
public class XmlDeserializer : IDeserializer
{
	[Token(Token = "0x170000B9")]
	[field: Token(Token = "0x40000CC")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x81427C", Offset = "0x81427C")]
	public CultureInfo Culture
	{
		[Token(Token = "0x60001A9")]
		[Address(RVA = "0x173C388", Offset = "0x173C388", VA = "0x173C388")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x81428C", Offset = "0x81428C")]
		set
		{
		}
	}

	[Token(Token = "0x60001AA")]
	[Address(RVA = "0x173C390", Offset = "0x173C390", VA = "0x173C390")]
	public XmlDeserializer()
	{
	}
}
