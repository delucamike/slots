using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Il2CppDummyDll;

namespace RestSharp;

[Token(Token = "0x2000004")]
public class Http : IHttp, IHttpFactory
{
	[Token(Token = "0x400000F")]
	[FieldOffset(Offset = "0x68")]
	private Encoding encoding;

	[Token(Token = "0x400001A")]
	[FieldOffset(Offset = "0xC0")]
	private readonly IDictionary<string, Action<HttpWebRequest, string>> restrictedHeaderActions;

	[Token(Token = "0x17000001")]
	protected bool HasParameters
	{
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x1745624", Offset = "0x1745624", VA = "0x1745624")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000002")]
	protected bool HasCookies
	{
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x1745680", Offset = "0x1745680", VA = "0x1745680")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000003")]
	protected bool HasBody
	{
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x1743128", Offset = "0x1743128", VA = "0x1743128")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000004")]
	protected bool HasFiles
	{
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x1744278", Offset = "0x1744278", VA = "0x1744278")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000005")]
	[field: Token(Token = "0x4000002")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812B1C", Offset = "0x812B1C")]
	public bool AlwaysMultipartFormData
	{
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x17442CC", Offset = "0x17442CC", VA = "0x17442CC", Slot = "40")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812C8C", Offset = "0x812C8C")]
		get
		{
			return default;
		}
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x17456E4", Offset = "0x17456E4", VA = "0x17456E4", Slot = "7")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812C9C", Offset = "0x812C9C")]
		set
		{
		}
	}

	[Token(Token = "0x17000006")]
	[field: Token(Token = "0x4000003")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812B2C", Offset = "0x812B2C")]
	public string UserAgent
	{
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x17453FC", Offset = "0x17453FC", VA = "0x17453FC", Slot = "8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812CAC", Offset = "0x812CAC")]
		get
		{
			return null;
		}
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x17456F0", Offset = "0x17456F0", VA = "0x17456F0", Slot = "9")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812CBC", Offset = "0x812CBC")]
		set
		{
		}
	}

	[Token(Token = "0x17000007")]
	[field: Token(Token = "0x4000004")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812B3C", Offset = "0x812B3C")]
	public int Timeout
	{
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x1745404", Offset = "0x1745404", VA = "0x1745404", Slot = "41")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812CCC", Offset = "0x812CCC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x17456F8", Offset = "0x17456F8", VA = "0x17456F8", Slot = "10")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812CDC", Offset = "0x812CDC")]
		set
		{
		}
	}

	[Token(Token = "0x17000008")]
	[field: Token(Token = "0x4000005")]
	[field: FieldOffset(Offset = "0x24")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812B4C", Offset = "0x812B4C")]
	public int ReadWriteTimeout
	{
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x174540C", Offset = "0x174540C", VA = "0x174540C", Slot = "42")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812CEC", Offset = "0x812CEC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x1745700", Offset = "0x1745700", VA = "0x1745700", Slot = "11")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812CFC", Offset = "0x812CFC")]
		set
		{
		}
	}

	[Token(Token = "0x17000009")]
	[field: Token(Token = "0x4000006")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812B5C", Offset = "0x812B5C")]
	public ICredentials Credentials
	{
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x1745414", Offset = "0x1745414", VA = "0x1745414", Slot = "43")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812D0C", Offset = "0x812D0C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x1745708", Offset = "0x1745708", VA = "0x1745708", Slot = "6")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812D1C", Offset = "0x812D1C")]
		set
		{
		}
	}

	[Token(Token = "0x1700000A")]
	[field: Token(Token = "0x4000007")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812B6C", Offset = "0x812B6C")]
	public CookieContainer CookieContainer
	{
		[Token(Token = "0x6000026")]
		[Address(RVA = "0x1745710", Offset = "0x1745710", VA = "0x1745710", Slot = "44")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812D2C", Offset = "0x812D2C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x1745718", Offset = "0x1745718", VA = "0x1745718", Slot = "5")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812D3C", Offset = "0x812D3C")]
		set
		{
		}
	}

	[Token(Token = "0x1700000B")]
	[field: Token(Token = "0x4000008")]
	[field: FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812B7C", Offset = "0x812B7C")]
	public Action<Stream> ResponseWriter
	{
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x1745720", Offset = "0x1745720", VA = "0x1745720", Slot = "45")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812D4C", Offset = "0x812D4C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x1745728", Offset = "0x1745728", VA = "0x1745728", Slot = "4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812D5C", Offset = "0x812D5C")]
		set
		{
		}
	}

	[Token(Token = "0x1700000C")]
	[field: Token(Token = "0x4000009")]
	[field: FieldOffset(Offset = "0x40")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812B8C", Offset = "0x812B8C")]
	public IList<HttpFile> Files
	{
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x17456DC", Offset = "0x17456DC", VA = "0x17456DC", Slot = "20")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812D6C", Offset = "0x812D6C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x1745730", Offset = "0x1745730", VA = "0x1745730")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812D7C", Offset = "0x812D7C")]
		private set
		{
		}
	}

	[Token(Token = "0x1700000D")]
	[field: Token(Token = "0x400000A")]
	[field: FieldOffset(Offset = "0x48")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812B9C", Offset = "0x812B9C")]
	public bool FollowRedirects
	{
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x174542C", Offset = "0x174542C", VA = "0x174542C", Slot = "46")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812D8C", Offset = "0x812D8C")]
		get
		{
			return default;
		}
		[Token(Token = "0x600002D")]
		[Address(RVA = "0x1745738", Offset = "0x1745738", VA = "0x1745738", Slot = "12")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812D9C", Offset = "0x812D9C")]
		set
		{
		}
	}

	[Token(Token = "0x1700000E")]
	[field: Token(Token = "0x400000B")]
	[field: FieldOffset(Offset = "0x49")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812BAC", Offset = "0x812BAC")]
	public bool Pipelined
	{
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x1745744", Offset = "0x1745744", VA = "0x1745744", Slot = "47")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812DAC", Offset = "0x812DAC")]
		get
		{
			return default;
		}
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x174574C", Offset = "0x174574C", VA = "0x174574C", Slot = "13")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812DBC", Offset = "0x812DBC")]
		set
		{
		}
	}

	[Token(Token = "0x1700000F")]
	[field: Token(Token = "0x400000C")]
	[field: FieldOffset(Offset = "0x50")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812BBC", Offset = "0x812BBC")]
	public X509CertificateCollection ClientCertificates
	{
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x17453F4", Offset = "0x17453F4", VA = "0x17453F4", Slot = "48")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812DCC", Offset = "0x812DCC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x1745758", Offset = "0x1745758", VA = "0x1745758", Slot = "14")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812DDC", Offset = "0x812DDC")]
		set
		{
		}
	}

	[Token(Token = "0x17000010")]
	[field: Token(Token = "0x400000D")]
	[field: FieldOffset(Offset = "0x58")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812BCC", Offset = "0x812BCC")]
	public int? MaxRedirects
	{
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x1745434", Offset = "0x1745434", VA = "0x1745434", Slot = "49")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812DEC", Offset = "0x812DEC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x1745760", Offset = "0x1745760", VA = "0x1745760", Slot = "15")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812DFC", Offset = "0x812DFC")]
		set
		{
		}
	}

	[Token(Token = "0x17000011")]
	[field: Token(Token = "0x400000E")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812BDC", Offset = "0x812BDC")]
	public bool UseDefaultCredentials
	{
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x1744C18", Offset = "0x1744C18", VA = "0x1744C18", Slot = "50")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812E0C", Offset = "0x812E0C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x1745768", Offset = "0x1745768", VA = "0x1745768", Slot = "16")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812E1C", Offset = "0x812E1C")]
		set
		{
		}
	}

	[Token(Token = "0x17000012")]
	public Encoding Encoding
	{
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x1745774", Offset = "0x1745774", VA = "0x1745774", Slot = "51")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x174577C", Offset = "0x174577C", VA = "0x174577C", Slot = "17")]
		set
		{
		}
	}

	[Token(Token = "0x17000013")]
	[field: Token(Token = "0x4000010")]
	[field: FieldOffset(Offset = "0x70")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812BEC", Offset = "0x812BEC")]
	public IList<HttpHeader> Headers
	{
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x1745784", Offset = "0x1745784", VA = "0x1745784", Slot = "18")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812E2C", Offset = "0x812E2C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x174578C", Offset = "0x174578C", VA = "0x174578C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812E3C", Offset = "0x812E3C")]
		private set
		{
		}
	}

	[Token(Token = "0x17000014")]
	[field: Token(Token = "0x4000011")]
	[field: FieldOffset(Offset = "0x78")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812BFC", Offset = "0x812BFC")]
	public IList<HttpParameter> Parameters
	{
		[Token(Token = "0x600003A")]
		[Address(RVA = "0x1745678", Offset = "0x1745678", VA = "0x1745678", Slot = "19")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812E4C", Offset = "0x812E4C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x1745794", Offset = "0x1745794", VA = "0x1745794")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812E5C", Offset = "0x812E5C")]
		private set
		{
		}
	}

	[Token(Token = "0x17000015")]
	[field: Token(Token = "0x4000012")]
	[field: FieldOffset(Offset = "0x80")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812C0C", Offset = "0x812C0C")]
	public IList<HttpCookie> Cookies
	{
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x17456D4", Offset = "0x17456D4", VA = "0x17456D4", Slot = "21")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812E6C", Offset = "0x812E6C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x174579C", Offset = "0x174579C", VA = "0x174579C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812E7C", Offset = "0x812E7C")]
		private set
		{
		}
	}

	[Token(Token = "0x17000016")]
	[field: Token(Token = "0x4000013")]
	[field: FieldOffset(Offset = "0x88")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812C1C", Offset = "0x812C1C")]
	public string RequestBody
	{
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x1744B98", Offset = "0x1744B98", VA = "0x1744B98", Slot = "52")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812E8C", Offset = "0x812E8C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600003F")]
		[Address(RVA = "0x17457A4", Offset = "0x17457A4", VA = "0x17457A4", Slot = "22")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812E9C", Offset = "0x812E9C")]
		set
		{
		}
	}

	[Token(Token = "0x17000017")]
	[field: Token(Token = "0x4000014")]
	[field: FieldOffset(Offset = "0x90")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812C2C", Offset = "0x812C2C")]
	public string RequestContentType
	{
		[Token(Token = "0x6000040")]
		[Address(RVA = "0x17431B4", Offset = "0x17431B4", VA = "0x17431B4", Slot = "53")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812EAC", Offset = "0x812EAC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000041")]
		[Address(RVA = "0x17457AC", Offset = "0x17457AC", VA = "0x17457AC", Slot = "23")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812EBC", Offset = "0x812EBC")]
		set
		{
		}
	}

	[Token(Token = "0x17000018")]
	[field: Token(Token = "0x4000015")]
	[field: FieldOffset(Offset = "0x98")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812C3C", Offset = "0x812C3C")]
	public byte[] RequestBodyBytes
	{
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x1744B90", Offset = "0x1744B90", VA = "0x1744B90", Slot = "54")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812ECC", Offset = "0x812ECC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x17457B4", Offset = "0x17457B4", VA = "0x17457B4", Slot = "26")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812EDC", Offset = "0x812EDC")]
		set
		{
		}
	}

	[Token(Token = "0x17000019")]
	[field: Token(Token = "0x4000016")]
	[field: FieldOffset(Offset = "0xA0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812C4C", Offset = "0x812C4C")]
	public Uri Url
	{
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x1742D54", Offset = "0x1742D54", VA = "0x1742D54", Slot = "55")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812EEC", Offset = "0x812EEC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x17457BC", Offset = "0x17457BC", VA = "0x17457BC", Slot = "27")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812EFC", Offset = "0x812EFC")]
		set
		{
		}
	}

	[Token(Token = "0x1700001A")]
	[field: Token(Token = "0x4000017")]
	[field: FieldOffset(Offset = "0xA8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812C5C", Offset = "0x812C5C")]
	public bool PreAuthenticate
	{
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x1744C20", Offset = "0x1744C20", VA = "0x1744C20", Slot = "56")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812F0C", Offset = "0x812F0C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x17457C4", Offset = "0x17457C4", VA = "0x17457C4", Slot = "24")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812F1C", Offset = "0x812F1C")]
		set
		{
		}
	}

	[Token(Token = "0x1700001B")]
	[field: Token(Token = "0x4000018")]
	[field: FieldOffset(Offset = "0xB0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812C6C", Offset = "0x812C6C")]
	public IWebProxy Proxy
	{
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x174541C", Offset = "0x174541C", VA = "0x174541C", Slot = "57")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812F2C", Offset = "0x812F2C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x17457D0", Offset = "0x17457D0", VA = "0x17457D0", Slot = "30")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812F3C", Offset = "0x812F3C")]
		set
		{
		}
	}

	[Token(Token = "0x1700001C")]
	[field: Token(Token = "0x4000019")]
	[field: FieldOffset(Offset = "0xB8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812C7C", Offset = "0x812C7C")]
	public RequestCachePolicy CachePolicy
	{
		[Token(Token = "0x600004A")]
		[Address(RVA = "0x1745424", Offset = "0x1745424", VA = "0x1745424", Slot = "58")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812F4C", Offset = "0x812F4C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x17457D8", Offset = "0x17457D8", VA = "0x17457D8", Slot = "25")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812F5C", Offset = "0x812F5C")]
		set
		{
		}
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x17428F8", Offset = "0x17428F8", VA = "0x17428F8", Slot = "32")]
	public HttpResponse Post()
	{
		return null;
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x1742990", Offset = "0x1742990", VA = "0x1742990", Slot = "33")]
	public HttpResponse Put()
	{
		return null;
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x17429E0", Offset = "0x17429E0", VA = "0x17429E0", Slot = "34")]
	public HttpResponse Get()
	{
		return null;
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x1742B4C", Offset = "0x1742B4C", VA = "0x1742B4C", Slot = "35")]
	public HttpResponse Head()
	{
		return null;
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x1742B9C", Offset = "0x1742B9C", VA = "0x1742B9C", Slot = "36")]
	public HttpResponse Options()
	{
		return null;
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x1742BEC", Offset = "0x1742BEC", VA = "0x1742BEC", Slot = "37")]
	public HttpResponse Delete()
	{
		return null;
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x1742C3C", Offset = "0x1742C3C", VA = "0x1742C3C", Slot = "38")]
	public HttpResponse Patch()
	{
		return null;
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x1742C8C", Offset = "0x1742C8C", VA = "0x1742C8C", Slot = "39")]
	public HttpResponse Merge()
	{
		return null;
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x1742CDC", Offset = "0x1742CDC", VA = "0x1742CDC", Slot = "29")]
	public HttpResponse AsGet(string httpMethod)
	{
		return null;
	}

	[Token(Token = "0x600000F")]
	[Address(RVA = "0x1742D18", Offset = "0x1742D18", VA = "0x1742D18", Slot = "28")]
	public HttpResponse AsPost(string httpMethod)
	{
		return null;
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x1742A30", Offset = "0x1742A30", VA = "0x1742A30")]
	private HttpResponse GetStyleMethodInternal(string method)
	{
		return null;
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0x1742948", Offset = "0x1742948", VA = "0x1742948")]
	private HttpResponse PostPutInternal(string method)
	{
		return null;
	}

	[Token(Token = "0x6000012")]
	[Address(RVA = "0x1743598", Offset = "0x1743598", VA = "0x1743598")]
	private void ExtractErrorResponse(HttpResponse httpResponse, Exception ex)
	{
	}

	[Token(Token = "0x6000013")]
	[Address(RVA = "0x17433A0", Offset = "0x17433A0", VA = "0x17433A0")]
	private HttpResponse GetResponse(HttpWebRequest request)
	{
		return null;
	}

	[Token(Token = "0x6000014")]
	[Address(RVA = "0x1743758", Offset = "0x1743758", VA = "0x1743758")]
	private static HttpWebResponse GetRawResponse(HttpWebRequest request)
	{
		return null;
	}

	[Token(Token = "0x6000015")]
	[Address(RVA = "0x17431BC", Offset = "0x17431BC", VA = "0x17431BC")]
	private void WriteRequestBody(HttpWebRequest webRequest)
	{
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x1742D5C", Offset = "0x1742D5C", VA = "0x1742D5C")]
	private HttpWebRequest ConfigureWebRequest(string method, Uri url)
	{
		return null;
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0x174543C", Offset = "0x174543C", VA = "0x174543C", Slot = "31")]
	public IHttp Create()
	{
		return null;
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x1745494", Offset = "0x1745494", VA = "0x1745494")]
	public Http()
	{
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0x1745D2C", Offset = "0x1745D2C", VA = "0x1745D2C")]
	private void AddSyncHeaderActions()
	{
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0x17457E0", Offset = "0x17457E0", VA = "0x17457E0")]
	private void AddSharedHeaderActions()
	{
	}

	[Token(Token = "0x600004F")]
	[Address(RVA = "0x17464E4", Offset = "0x17464E4", VA = "0x17464E4")]
	private static string GetMultipartFormContentType()
	{
		return null;
	}

	[Token(Token = "0x6000050")]
	[Address(RVA = "0x1746560", Offset = "0x1746560", VA = "0x1746560")]
	private static string GetMultipartFileHeader(HttpFile file)
	{
		return null;
	}

	[Token(Token = "0x6000051")]
	[Address(RVA = "0x17467B4", Offset = "0x17467B4", VA = "0x17467B4")]
	private string GetMultipartFormData(HttpParameter param)
	{
		return null;
	}

	[Token(Token = "0x6000052")]
	[Address(RVA = "0x1746A4C", Offset = "0x1746A4C", VA = "0x1746A4C")]
	private static string GetMultipartFooter()
	{
		return null;
	}

	[Token(Token = "0x6000053")]
	[Address(RVA = "0x1744C28", Offset = "0x1744C28", VA = "0x1744C28")]
	private void AppendHeaders(HttpWebRequest webRequest)
	{
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0x1745054", Offset = "0x1745054", VA = "0x1745054")]
	private void AppendCookies(HttpWebRequest webRequest)
	{
	}

	[Token(Token = "0x6000055")]
	[Address(RVA = "0x1746AF4", Offset = "0x1746AF4", VA = "0x1746AF4")]
	private string EncodeParameters()
	{
		return null;
	}

	[Token(Token = "0x6000056")]
	[Address(RVA = "0x17434A8", Offset = "0x17434A8", VA = "0x17434A8")]
	private void PreparePostBody(HttpWebRequest webRequest)
	{
	}

	[Token(Token = "0x6000057")]
	[Address(RVA = "0x1744BA0", Offset = "0x1744BA0", VA = "0x1744BA0")]
	private void WriteStringTo(Stream stream, string toWrite)
	{
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0x1744694", Offset = "0x1744694", VA = "0x1744694")]
	private void WriteMultipartFormData(Stream requestStream)
	{
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0x174394C", Offset = "0x174394C", VA = "0x174394C")]
	private void ExtractResponseData(HttpResponse response, HttpWebResponse webResponse)
	{
	}

	[Token(Token = "0x600005A")]
	[Address(RVA = "0x1746E3C", Offset = "0x1746E3C", VA = "0x1746E3C")]
	private void ProcessResponseStream(Stream webResponseStream, HttpResponse response)
	{
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0x1746F9C", Offset = "0x1746F9C", VA = "0x1746F9C")]
	private static void AddRange(HttpWebRequest r, string range)
	{
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0x17442D4", Offset = "0x17442D4", VA = "0x17442D4")]
	private long CalculateContentLength()
	{
		return default;
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0x17471AC", Offset = "0x17471AC", VA = "0x17471AC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x812F6C", Offset = "0x812F6C")]
	private long _003CCalculateContentLength_003Eb__156_0(long current, HttpParameter param)
	{
		return default;
	}
}
