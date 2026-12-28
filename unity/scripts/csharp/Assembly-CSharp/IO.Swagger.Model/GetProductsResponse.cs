using System.Collections.Generic;
using Il2CppDummyDll;

namespace IO.Swagger.Model;

[Token(Token = "0x20007EF")]
[Attribute(Name = "DataContractAttribute", RVA = "0x84BD78", Offset = "0x84BD78")]
public class GetProductsResponse
{
	[Token(Token = "0x170004B0")]
	[Attribute(Name = "DataMemberAttribute", RVA = "0x84BDE4", Offset = "0x84BDE4")]
	[Attribute(Name = "JsonPropertyAttribute", RVA = "0x84BDE4", Offset = "0x84BDE4")]
	[field: Token(Token = "0x4002885")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BD88", Offset = "0x84BD88")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84BD88", Offset = "0x84BD88")]
	public List<Product> Products
	{
		[Token(Token = "0x6002D1D")]
		[Address(RVA = "0x9034C8", Offset = "0x9034C8", VA = "0x9034C8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BDC4", Offset = "0x84BDC4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002D1E")]
		[Address(RVA = "0x9034D0", Offset = "0x9034D0", VA = "0x9034D0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BDD4", Offset = "0x84BDD4")]
		set
		{
		}
	}

	[Token(Token = "0x6002D1C")]
	[Address(RVA = "0x9034C0", Offset = "0x9034C0", VA = "0x9034C0")]
	public GetProductsResponse()
	{
	}

	[Token(Token = "0x6002D1F")]
	[Address(RVA = "0x9034D8", Offset = "0x9034D8", VA = "0x9034D8", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6002D20")]
	[Address(RVA = "0x903624", Offset = "0x903624", VA = "0x903624")]
	public string ToJson()
	{
		return null;
	}
}
