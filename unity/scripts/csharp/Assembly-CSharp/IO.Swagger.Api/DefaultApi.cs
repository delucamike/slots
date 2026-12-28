using System.Runtime.InteropServices;
using IO.Swagger.Client;
using IO.Swagger.Model;
using Il2CppDummyDll;

namespace IO.Swagger.Api;

[Token(Token = "0x20007EA")]
public class DefaultApi : IDefaultApi
{
	[Token(Token = "0x170004A5")]
	[field: Token(Token = "0x4002874")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84B9D8", Offset = "0x84B9D8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84B9D8", Offset = "0x84B9D8")]
	public ApiClient ApiClient
	{
		[Token(Token = "0x6002CEF")]
		[Address(RVA = "0x9003EC", Offset = "0x9003EC", VA = "0x9003EC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BA14", Offset = "0x84BA14")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002CF0")]
		[Address(RVA = "0x900298", Offset = "0x900298", VA = "0x900298")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BA24", Offset = "0x84BA24")]
		set
		{
		}
	}

	[Token(Token = "0x6002CEB")]
	[Address(RVA = "0x900204", Offset = "0x900204", VA = "0x900204")]
	public DefaultApi([Optional] ApiClient apiClient)
	{
	}

	[Token(Token = "0x6002CEC")]
	[Address(RVA = "0x9002A0", Offset = "0x9002A0", VA = "0x9002A0")]
	public DefaultApi(string basePath)
	{
	}

	[Token(Token = "0x6002CED")]
	[Address(RVA = "0x9003C0", Offset = "0x9003C0", VA = "0x9003C0")]
	public void SetBasePath(string basePath)
	{
	}

	[Token(Token = "0x6002CEE")]
	[Address(RVA = "0x9003FC", Offset = "0x9003FC", VA = "0x9003FC")]
	public string GetBasePath(string basePath)
	{
		return null;
	}

	[Token(Token = "0x6002CF1")]
	[Address(RVA = "0x90042C", Offset = "0x90042C", VA = "0x90042C", Slot = "4")]
	public GetProductResponse GetProduct(string productId)
	{
		return null;
	}

	[Token(Token = "0x6002CF2")]
	[Address(RVA = "0x901868", Offset = "0x901868", VA = "0x901868", Slot = "5")]
	public GetProductsResponse GetProducts(string promoCode, string userId)
	{
		return null;
	}
}
