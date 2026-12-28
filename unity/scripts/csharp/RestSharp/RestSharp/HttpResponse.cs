using System;
using System.Collections.Generic;
using System.Net;
using Il2CppDummyDll;

namespace RestSharp;

[Token(Token = "0x2000007")]
public class HttpResponse : IHttpResponse
{
	[Token(Token = "0x4000035")]
	[FieldOffset(Offset = "0x10")]
	private string content;

	[Token(Token = "0x1700002B")]
	[field: Token(Token = "0x4000036")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81322C", Offset = "0x81322C")]
	public string ContentType
	{
		[Token(Token = "0x6000089")]
		[Address(RVA = "0x1747680", Offset = "0x1747680", VA = "0x1747680", Slot = "4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81330C", Offset = "0x81330C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600008A")]
		[Address(RVA = "0x1746E2C", Offset = "0x1746E2C", VA = "0x1746E2C", Slot = "5")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81331C", Offset = "0x81331C")]
		set
		{
		}
	}

	[Token(Token = "0x1700002C")]
	[field: Token(Token = "0x4000037")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81323C", Offset = "0x81323C")]
	public long ContentLength
	{
		[Token(Token = "0x600008B")]
		[Address(RVA = "0x1747688", Offset = "0x1747688", VA = "0x1747688", Slot = "6")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81332C", Offset = "0x81332C")]
		get
		{
			return default;
		}
		[Token(Token = "0x600008C")]
		[Address(RVA = "0x1746E34", Offset = "0x1746E34", VA = "0x1746E34", Slot = "7")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81333C", Offset = "0x81333C")]
		set
		{
		}
	}

	[Token(Token = "0x1700002D")]
	[field: Token(Token = "0x4000038")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81324C", Offset = "0x81324C")]
	public string ContentEncoding
	{
		[Token(Token = "0x600008D")]
		[Address(RVA = "0x1747690", Offset = "0x1747690", VA = "0x1747690", Slot = "8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81334C", Offset = "0x81334C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600008E")]
		[Address(RVA = "0x1746E14", Offset = "0x1746E14", VA = "0x1746E14", Slot = "9")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81335C", Offset = "0x81335C")]
		set
		{
		}
	}

	[Token(Token = "0x1700002E")]
	public string Content
	{
		[Token(Token = "0x600008F")]
		[Address(RVA = "0x1747698", Offset = "0x1747698", VA = "0x1747698", Slot = "10")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700002F")]
	[field: Token(Token = "0x4000039")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81325C", Offset = "0x81325C")]
	public HttpStatusCode StatusCode
	{
		[Token(Token = "0x6000090")]
		[Address(RVA = "0x17476D0", Offset = "0x17476D0", VA = "0x17476D0", Slot = "11")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81336C", Offset = "0x81336C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000091")]
		[Address(RVA = "0x1746ECC", Offset = "0x1746ECC", VA = "0x1746ECC", Slot = "12")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81337C", Offset = "0x81337C")]
		set
		{
		}
	}

	[Token(Token = "0x17000030")]
	[field: Token(Token = "0x400003A")]
	[field: FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81326C", Offset = "0x81326C")]
	public string StatusDescription
	{
		[Token(Token = "0x6000092")]
		[Address(RVA = "0x17476D8", Offset = "0x17476D8", VA = "0x17476D8", Slot = "13")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81338C", Offset = "0x81338C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000093")]
		[Address(RVA = "0x1746ED4", Offset = "0x1746ED4", VA = "0x1746ED4", Slot = "14")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81339C", Offset = "0x81339C")]
		set
		{
		}
	}

	[Token(Token = "0x17000031")]
	[field: Token(Token = "0x400003B")]
	[field: FieldOffset(Offset = "0x40")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81327C", Offset = "0x81327C")]
	public byte[] RawBytes
	{
		[Token(Token = "0x6000094")]
		[Address(RVA = "0x17476C8", Offset = "0x17476C8", VA = "0x17476C8", Slot = "15")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8133AC", Offset = "0x8133AC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000095")]
		[Address(RVA = "0x1746F94", Offset = "0x1746F94", VA = "0x1746F94", Slot = "16")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8133BC", Offset = "0x8133BC")]
		set
		{
		}
	}

	[Token(Token = "0x17000032")]
	[field: Token(Token = "0x400003C")]
	[field: FieldOffset(Offset = "0x48")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81328C", Offset = "0x81328C")]
	public Uri ResponseUri
	{
		[Token(Token = "0x6000096")]
		[Address(RVA = "0x17476E0", Offset = "0x17476E0", VA = "0x17476E0", Slot = "17")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8133CC", Offset = "0x8133CC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000097")]
		[Address(RVA = "0x1746EDC", Offset = "0x1746EDC", VA = "0x1746EDC", Slot = "18")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8133DC", Offset = "0x8133DC")]
		set
		{
		}
	}

	[Token(Token = "0x17000033")]
	[field: Token(Token = "0x400003D")]
	[field: FieldOffset(Offset = "0x50")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81329C", Offset = "0x81329C")]
	public string Server
	{
		[Token(Token = "0x6000098")]
		[Address(RVA = "0x17476E8", Offset = "0x17476E8", VA = "0x17476E8", Slot = "19")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8133EC", Offset = "0x8133EC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000099")]
		[Address(RVA = "0x1746E1C", Offset = "0x1746E1C", VA = "0x1746E1C", Slot = "20")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8133FC", Offset = "0x8133FC")]
		set
		{
		}
	}

	[Token(Token = "0x17000034")]
	[field: Token(Token = "0x400003E")]
	[field: FieldOffset(Offset = "0x58")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8132AC", Offset = "0x8132AC")]
	public IList<HttpHeader> Headers
	{
		[Token(Token = "0x600009A")]
		[Address(RVA = "0x1746F74", Offset = "0x1746F74", VA = "0x1746F74", Slot = "21")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81340C", Offset = "0x81340C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x1747670", Offset = "0x1747670", VA = "0x1747670")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81341C", Offset = "0x81341C")]
		private set
		{
		}
	}

	[Token(Token = "0x17000035")]
	[field: Token(Token = "0x400003F")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8132BC", Offset = "0x8132BC")]
	public IList<HttpCookie> Cookies
	{
		[Token(Token = "0x600009C")]
		[Address(RVA = "0x1746EE4", Offset = "0x1746EE4", VA = "0x1746EE4", Slot = "22")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81342C", Offset = "0x81342C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600009D")]
		[Address(RVA = "0x1747678", Offset = "0x1747678", VA = "0x1747678")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81343C", Offset = "0x81343C")]
		private set
		{
		}
	}

	[Token(Token = "0x17000036")]
	[field: Token(Token = "0x4000040")]
	[field: FieldOffset(Offset = "0x68")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8132CC", Offset = "0x8132CC")]
	public ResponseStatus ResponseStatus
	{
		[Token(Token = "0x600009E")]
		[Address(RVA = "0x17476F0", Offset = "0x17476F0", VA = "0x17476F0", Slot = "23")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81344C", Offset = "0x81344C")]
		get
		{
			return default;
		}
		[Token(Token = "0x600009F")]
		[Address(RVA = "0x17436A0", Offset = "0x17436A0", VA = "0x17436A0", Slot = "24")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81345C", Offset = "0x81345C")]
		set
		{
		}
	}

	[Token(Token = "0x17000037")]
	[field: Token(Token = "0x4000041")]
	[field: FieldOffset(Offset = "0x70")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8132DC", Offset = "0x8132DC")]
	public string ErrorMessage
	{
		[Token(Token = "0x60000A0")]
		[Address(RVA = "0x17476F8", Offset = "0x17476F8", VA = "0x17476F8", Slot = "25")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81346C", Offset = "0x81346C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60000A1")]
		[Address(RVA = "0x17436A8", Offset = "0x17436A8", VA = "0x17436A8", Slot = "26")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81347C", Offset = "0x81347C")]
		set
		{
		}
	}

	[Token(Token = "0x17000038")]
	[field: Token(Token = "0x4000042")]
	[field: FieldOffset(Offset = "0x78")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8132EC", Offset = "0x8132EC")]
	public Exception ErrorException
	{
		[Token(Token = "0x60000A2")]
		[Address(RVA = "0x1747700", Offset = "0x1747700", VA = "0x1747700", Slot = "27")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81348C", Offset = "0x81348C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60000A3")]
		[Address(RVA = "0x17436B0", Offset = "0x17436B0", VA = "0x17436B0", Slot = "28")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81349C", Offset = "0x81349C")]
		set
		{
		}
	}

	[Token(Token = "0x17000039")]
	[field: Token(Token = "0x4000043")]
	[field: FieldOffset(Offset = "0x80")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8132FC", Offset = "0x8132FC")]
	public Version ProtocolVersion
	{
		[Token(Token = "0x60000A4")]
		[Address(RVA = "0x1747708", Offset = "0x1747708", VA = "0x1747708", Slot = "29")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8134AC", Offset = "0x8134AC")]
		get
		{
			return null;
		}
		[Token(Token = "0x60000A5")]
		[Address(RVA = "0x1746E24", Offset = "0x1746E24", VA = "0x1746E24", Slot = "30")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8134BC", Offset = "0x8134BC")]
		set
		{
		}
	}

	[Token(Token = "0x6000088")]
	[Address(RVA = "0x17436B8", Offset = "0x17436B8", VA = "0x17436B8")]
	public HttpResponse()
	{
	}
}
