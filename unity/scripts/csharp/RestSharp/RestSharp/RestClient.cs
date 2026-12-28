using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Cache;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using Il2CppDummyDll;
using RestSharp.Authenticators;
using RestSharp.Deserializers;

namespace RestSharp;

[Token(Token = "0x200001B")]
public class RestClient : IRestClient
{
	[Token(Token = "0x4000081")]
	[FieldOffset(Offset = "0x0")]
	private static readonly Version version;

	[Token(Token = "0x4000082")]
	[FieldOffset(Offset = "0x10")]
	public IHttpFactory HttpFactory;

	[Token(Token = "0x4000094")]
	[FieldOffset(Offset = "0x90")]
	private readonly Regex structuredSyntaxSuffixRegex;

	[Token(Token = "0x4000095")]
	[FieldOffset(Offset = "0x98")]
	private readonly Regex structuredSyntaxSuffixWildcardRegex;

	[Token(Token = "0x17000087")]
	[field: Token(Token = "0x4000083")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813B0C", Offset = "0x813B0C")]
	public int? MaxRedirects
	{
		[Token(Token = "0x6000123")]
		[Address(RVA = "0x17477D0", Offset = "0x17477D0", VA = "0x17477D0", Slot = "5")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813C1C", Offset = "0x813C1C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000088")]
	[field: Token(Token = "0x4000084")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813B1C", Offset = "0x813B1C")]
	public X509CertificateCollection ClientCertificates
	{
		[Token(Token = "0x6000124")]
		[Address(RVA = "0x17477D8", Offset = "0x17477D8", VA = "0x17477D8", Slot = "6")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813C2C", Offset = "0x813C2C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000089")]
	[field: Token(Token = "0x4000085")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813B2C", Offset = "0x813B2C")]
	public IWebProxy Proxy
	{
		[Token(Token = "0x6000125")]
		[Address(RVA = "0x17477E0", Offset = "0x17477E0", VA = "0x17477E0", Slot = "7")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813C3C", Offset = "0x813C3C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700008A")]
	[field: Token(Token = "0x4000086")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813B3C", Offset = "0x813B3C")]
	public RequestCachePolicy CachePolicy
	{
		[Token(Token = "0x6000126")]
		[Address(RVA = "0x17477E8", Offset = "0x17477E8", VA = "0x17477E8", Slot = "8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813C4C", Offset = "0x813C4C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700008B")]
	[field: Token(Token = "0x4000087")]
	[field: FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813B4C", Offset = "0x813B4C")]
	public bool Pipelined
	{
		[Token(Token = "0x6000127")]
		[Address(RVA = "0x17477F0", Offset = "0x17477F0", VA = "0x17477F0", Slot = "9")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813C5C", Offset = "0x813C5C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700008C")]
	[field: Token(Token = "0x4000088")]
	[field: FieldOffset(Offset = "0x39")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813B5C", Offset = "0x813B5C")]
	public bool FollowRedirects
	{
		[Token(Token = "0x6000128")]
		[Address(RVA = "0x17477F8", Offset = "0x17477F8", VA = "0x17477F8", Slot = "10")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813C6C", Offset = "0x813C6C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000129")]
		[Address(RVA = "0x1747800", Offset = "0x1747800", VA = "0x1747800", Slot = "11")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813C7C", Offset = "0x813C7C")]
		set
		{
		}
	}

	[Token(Token = "0x1700008D")]
	[field: Token(Token = "0x4000089")]
	[field: FieldOffset(Offset = "0x40")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813B6C", Offset = "0x813B6C")]
	public CookieContainer CookieContainer
	{
		[Token(Token = "0x600012A")]
		[Address(RVA = "0x174780C", Offset = "0x174780C", VA = "0x174780C", Slot = "12")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813C8C", Offset = "0x813C8C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700008E")]
	[field: Token(Token = "0x400008A")]
	[field: FieldOffset(Offset = "0x48")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813B7C", Offset = "0x813B7C")]
	public string UserAgent
	{
		[Token(Token = "0x600012B")]
		[Address(RVA = "0x1747814", Offset = "0x1747814", VA = "0x1747814", Slot = "13")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813C9C", Offset = "0x813C9C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700008F")]
	[field: Token(Token = "0x400008B")]
	[field: FieldOffset(Offset = "0x50")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813B8C", Offset = "0x813B8C")]
	public int Timeout
	{
		[Token(Token = "0x600012C")]
		[Address(RVA = "0x174781C", Offset = "0x174781C", VA = "0x174781C", Slot = "14")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813CAC", Offset = "0x813CAC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000090")]
	[field: Token(Token = "0x400008C")]
	[field: FieldOffset(Offset = "0x54")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813B9C", Offset = "0x813B9C")]
	public int ReadWriteTimeout
	{
		[Token(Token = "0x600012D")]
		[Address(RVA = "0x1747824", Offset = "0x1747824", VA = "0x1747824", Slot = "15")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813CBC", Offset = "0x813CBC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000091")]
	[field: Token(Token = "0x400008D")]
	[field: FieldOffset(Offset = "0x58")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813BAC", Offset = "0x813BAC")]
	public IAuthenticator Authenticator
	{
		[Token(Token = "0x600012E")]
		[Address(RVA = "0x174782C", Offset = "0x174782C", VA = "0x174782C", Slot = "16")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813CCC", Offset = "0x813CCC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000092")]
	[field: Token(Token = "0x400008E")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813BBC", Offset = "0x813BBC")]
	public virtual Uri BaseUrl
	{
		[Token(Token = "0x600012F")]
		[Address(RVA = "0x1747834", Offset = "0x1747834", VA = "0x1747834", Slot = "17")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813CDC", Offset = "0x813CDC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x174783C", Offset = "0x174783C", VA = "0x174783C", Slot = "18")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813CEC", Offset = "0x813CEC")]
		set
		{
		}
	}

	[Token(Token = "0x17000093")]
	[field: Token(Token = "0x400008F")]
	[field: FieldOffset(Offset = "0x68")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813BCC", Offset = "0x813BCC")]
	public Encoding Encoding
	{
		[Token(Token = "0x6000131")]
		[Address(RVA = "0x1747844", Offset = "0x1747844", VA = "0x1747844", Slot = "19")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813CFC", Offset = "0x813CFC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000132")]
		[Address(RVA = "0x174784C", Offset = "0x174784C", VA = "0x174784C", Slot = "20")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813D0C", Offset = "0x813D0C")]
		set
		{
		}
	}

	[Token(Token = "0x17000094")]
	[field: Token(Token = "0x4000090")]
	[field: FieldOffset(Offset = "0x70")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813BDC", Offset = "0x813BDC")]
	public bool PreAuthenticate
	{
		[Token(Token = "0x6000133")]
		[Address(RVA = "0x1747854", Offset = "0x1747854", VA = "0x1747854", Slot = "21")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813D1C", Offset = "0x813D1C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000095")]
	[field: Token(Token = "0x4000091")]
	[field: FieldOffset(Offset = "0x78")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813BEC", Offset = "0x813BEC")]
	private IDictionary<string, IDeserializer> ContentHandlers
	{
		[Token(Token = "0x6000136")]
		[Address(RVA = "0x1747EA8", Offset = "0x1747EA8", VA = "0x1747EA8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813D2C", Offset = "0x813D2C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000137")]
		[Address(RVA = "0x1747B58", Offset = "0x1747B58", VA = "0x1747B58")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813D3C", Offset = "0x813D3C")]
		set
		{
		}
	}

	[Token(Token = "0x17000096")]
	[field: Token(Token = "0x4000092")]
	[field: FieldOffset(Offset = "0x80")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813BFC", Offset = "0x813BFC")]
	private IList<string> AcceptTypes
	{
		[Token(Token = "0x6000138")]
		[Address(RVA = "0x1747EB0", Offset = "0x1747EB0", VA = "0x1747EB0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813D4C", Offset = "0x813D4C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000139")]
		[Address(RVA = "0x1747B60", Offset = "0x1747B60", VA = "0x1747B60")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813D5C", Offset = "0x813D5C")]
		set
		{
		}
	}

	[Token(Token = "0x17000097")]
	[field: Token(Token = "0x4000093")]
	[field: FieldOffset(Offset = "0x88")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813C0C", Offset = "0x813C0C")]
	public IList<Parameter> DefaultParameters
	{
		[Token(Token = "0x600013A")]
		[Address(RVA = "0x1747EB8", Offset = "0x1747EB8", VA = "0x1747EB8", Slot = "4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813D6C", Offset = "0x813D6C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600013B")]
		[Address(RVA = "0x1747B68", Offset = "0x1747B68", VA = "0x1747B68")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813D7C", Offset = "0x813D7C")]
		private set
		{
		}
	}

	[Token(Token = "0x6000134")]
	[Address(RVA = "0x174785C", Offset = "0x174785C", VA = "0x174785C")]
	public RestClient()
	{
	}

	[Token(Token = "0x6000135")]
	[Address(RVA = "0x1747DAC", Offset = "0x1747DAC", VA = "0x1747DAC")]
	public RestClient(string baseUrl)
	{
	}

	[Token(Token = "0x600013C")]
	[Address(RVA = "0x1747B70", Offset = "0x1747B70", VA = "0x1747B70", Slot = "22")]
	public void AddHandler(string contentType, IDeserializer deserializer)
	{
	}

	[Token(Token = "0x600013D")]
	[Address(RVA = "0x17481B0", Offset = "0x17481B0", VA = "0x17481B0")]
	private void AuthenticateIfNeeded(RestClient client, IRestRequest request)
	{
	}

	[Token(Token = "0x600013E")]
	[Address(RVA = "0x1748284", Offset = "0x1748284", VA = "0x1748284", Slot = "23")]
	public Uri BuildUri(IRestRequest request)
	{
		return null;
	}

	[Token(Token = "0x600013F")]
	[Address(RVA = "0x17491B4", Offset = "0x17491B4", VA = "0x17491B4")]
	private static string EncodeParameters(IEnumerable<Parameter> parameters)
	{
		return null;
	}

	[Token(Token = "0x6000140")]
	[Address(RVA = "0x17492A8", Offset = "0x17492A8", VA = "0x17492A8")]
	private static string EncodeParameter(Parameter parameter)
	{
		return null;
	}

	[Token(Token = "0x6000141")]
	[Address(RVA = "0x17493E8", Offset = "0x17493E8", VA = "0x17493E8")]
	private void ConfigureHttp(IRestRequest request, IHttp http)
	{
	}

	[Token(Token = "0x6000142")]
	[Address(RVA = "0x174BD70", Offset = "0x174BD70", VA = "0x174BD70")]
	private void ConfigureProxy(IHttp http)
	{
	}

	[Token(Token = "0x6000143")]
	[Address(RVA = "0x174BE48", Offset = "0x174BE48", VA = "0x174BE48")]
	private static RestResponse ConvertToRestResponse(IRestRequest request, HttpResponse httpResponse)
	{
		return null;
	}

	[Token(Token = "0x6000144")]
	[Address(RVA = "0x174C838", Offset = "0x174C838", VA = "0x174C838", Slot = "24")]
	public virtual IRestResponse Execute(IRestRequest request)
	{
		return null;
	}

	[Token(Token = "0x6000145")]
	[Address(RVA = "0x174CA94", Offset = "0x174CA94", VA = "0x174CA94")]
	private IRestResponse Execute(IRestRequest request, string httpMethod, Func<IHttp, string, HttpResponse> getResponse)
	{
		return null;
	}

	[Token(Token = "0x6000146")]
	[Address(RVA = "0x174CF5C", Offset = "0x174CF5C", VA = "0x174CF5C")]
	private static HttpResponse DoExecuteAsGet(IHttp http, string method)
	{
		return null;
	}

	[Token(Token = "0x6000147")]
	[Address(RVA = "0x174D01C", Offset = "0x174D01C", VA = "0x174D01C")]
	private static HttpResponse DoExecuteAsPost(IHttp http, string method)
	{
		return null;
	}
}
