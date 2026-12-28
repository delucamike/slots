using System.Globalization;
using Il2CppDummyDll;

namespace RestSharp.Deserializers;

[Token(Token = "0x200002A")]
public class JsonDeserializer : IDeserializer
{
	[Token(Token = "0x170000B8")]
	[field: Token(Token = "0x40000CB")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x81425C", Offset = "0x81425C")]
	public CultureInfo Culture
	{
		[Token(Token = "0x60001A7")]
		[Address(RVA = "0x173C304", Offset = "0x173C304", VA = "0x173C304")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x81426C", Offset = "0x81426C")]
		set
		{
		}
	}

	[Token(Token = "0x60001A8")]
	[Address(RVA = "0x173C30C", Offset = "0x173C30C", VA = "0x173C30C")]
	public JsonDeserializer()
	{
	}
}
