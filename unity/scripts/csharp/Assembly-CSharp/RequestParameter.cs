using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x200065E")]
public class RequestParameter
{
	[Token(Token = "0x4002493")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private string _baseUrl;

	[Token(Token = "0x4002494")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private string _requestUrl;

	[Token(Token = "0x4002495")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private Dictionary<string, object> _urlParam;

	[Token(Token = "0x4002496")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private Dictionary<string, object> _bodyParam;

	[Token(Token = "0x4002497")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private object _listBodyParam;

	[Token(Token = "0x4002498")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private Dictionary<string, object> _headerParam;

	[Token(Token = "0x4002499")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private RequestMode _mode;

	[Token(Token = "0x400249A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x44")]
	private RequestType _type;

	[Token(Token = "0x400249B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private RequestParameterType _paramType;

	[Token(Token = "0x400249C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
	private RequestEncodingMode _encodingMode;

	[Token(Token = "0x400249D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private RequestRetryMode _retryMode;

	[Token(Token = "0x400249E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private string _progressText;

	[Token(Token = "0x400249F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	private RequestProgressFeedback _progressFeedback;

	[Token(Token = "0x40024A0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x64")]
	private RequestErrorFeedback _errorFeedback;

	[Token(Token = "0x40024A1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	private string _getUrl;

	[Token(Token = "0x40024A2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	private Dictionary<string, string> _getHeader;

	[Token(Token = "0x40024A3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	private string _postUrl;

	[Token(Token = "0x40024A4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	private Dictionary<string, string> _postHeader;

	[Token(Token = "0x40024A5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
	private byte[] _postData;

	[Token(Token = "0x17000340")]
	public RequestMode Mode
	{
		[Token(Token = "0x600248E")]
		[Address(RVA = "0xA21394", Offset = "0xA21394", VA = "0xA21394")]
		get
		{
			return default;
		}
		[Token(Token = "0x600248F")]
		[Address(RVA = "0xA202A8", Offset = "0xA202A8", VA = "0xA202A8")]
		set
		{
		}
	}

	[Token(Token = "0x17000341")]
	public RequestType Type
	{
		[Token(Token = "0x6002490")]
		[Address(RVA = "0xA2139C", Offset = "0xA2139C", VA = "0xA2139C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002491")]
		[Address(RVA = "0xA213A4", Offset = "0xA213A4", VA = "0xA213A4")]
		set
		{
		}
	}

	[Token(Token = "0x17000342")]
	public RequestParameterType ParamType
	{
		[Token(Token = "0x6002492")]
		[Address(RVA = "0xA213AC", Offset = "0xA213AC", VA = "0xA213AC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002493")]
		[Address(RVA = "0xA213B4", Offset = "0xA213B4", VA = "0xA213B4")]
		set
		{
		}
	}

	[Token(Token = "0x17000343")]
	public RequestEncodingMode EncodingMode
	{
		[Token(Token = "0x6002494")]
		[Address(RVA = "0xA213BC", Offset = "0xA213BC", VA = "0xA213BC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002495")]
		[Address(RVA = "0xA213C4", Offset = "0xA213C4", VA = "0xA213C4")]
		set
		{
		}
	}

	[Token(Token = "0x17000344")]
	public RequestRetryMode RetryMode
	{
		[Token(Token = "0x6002496")]
		[Address(RVA = "0xA213CC", Offset = "0xA213CC", VA = "0xA213CC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002497")]
		[Address(RVA = "0xA213D4", Offset = "0xA213D4", VA = "0xA213D4")]
		set
		{
		}
	}

	[Token(Token = "0x17000345")]
	public string ProgressText
	{
		[Token(Token = "0x6002498")]
		[Address(RVA = "0xA213DC", Offset = "0xA213DC", VA = "0xA213DC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002499")]
		[Address(RVA = "0xA213E4", Offset = "0xA213E4", VA = "0xA213E4")]
		set
		{
		}
	}

	[Token(Token = "0x17000346")]
	public RequestProgressFeedback ProgressFeedback
	{
		[Token(Token = "0x600249A")]
		[Address(RVA = "0xA213EC", Offset = "0xA213EC", VA = "0xA213EC")]
		get
		{
			return default;
		}
		[Token(Token = "0x600249B")]
		[Address(RVA = "0xA213F4", Offset = "0xA213F4", VA = "0xA213F4")]
		set
		{
		}
	}

	[Token(Token = "0x17000347")]
	public RequestErrorFeedback ErrorFeedback
	{
		[Token(Token = "0x600249C")]
		[Address(RVA = "0xA213FC", Offset = "0xA213FC", VA = "0xA213FC")]
		get
		{
			return default;
		}
		[Token(Token = "0x600249D")]
		[Address(RVA = "0xA21404", Offset = "0xA21404", VA = "0xA21404")]
		set
		{
		}
	}

	[Token(Token = "0x17000348")]
	public string RequestUrl
	{
		[Token(Token = "0x600249E")]
		[Address(RVA = "0xA2140C", Offset = "0xA2140C", VA = "0xA2140C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600249F")]
		[Address(RVA = "0xA21414", Offset = "0xA21414", VA = "0xA21414")]
		set
		{
		}
	}

	[Token(Token = "0x17000349")]
	public string BaseUrl
	{
		[Token(Token = "0x60024A0")]
		[Address(RVA = "0xA2141C", Offset = "0xA2141C", VA = "0xA2141C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60024A1")]
		[Address(RVA = "0xA21424", Offset = "0xA21424", VA = "0xA21424")]
		set
		{
		}
	}

	[Token(Token = "0x1700034A")]
	public string GetUrl
	{
		[Token(Token = "0x60024A2")]
		[Address(RVA = "0xA2142C", Offset = "0xA2142C", VA = "0xA2142C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700034B")]
	public Dictionary<string, string> GetHeader
	{
		[Token(Token = "0x60024A3")]
		[Address(RVA = "0xA21434", Offset = "0xA21434", VA = "0xA21434")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700034C")]
	public string PostUrl
	{
		[Token(Token = "0x60024A4")]
		[Address(RVA = "0xA2143C", Offset = "0xA2143C", VA = "0xA2143C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700034D")]
	public Dictionary<string, string> PostHeader
	{
		[Token(Token = "0x60024A5")]
		[Address(RVA = "0xA21444", Offset = "0xA21444", VA = "0xA21444")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700034E")]
	public byte[] PostData
	{
		[Token(Token = "0x60024A6")]
		[Address(RVA = "0xA2144C", Offset = "0xA2144C", VA = "0xA2144C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700034F")]
	[field: Token(Token = "0x40024A6")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x90")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845EE8", Offset = "0x845EE8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845EE8", Offset = "0x845EE8")]
	public bool UseListJsonInBody
	{
		[Token(Token = "0x60024A7")]
		[Address(RVA = "0xA21454", Offset = "0xA21454", VA = "0xA21454")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845F24", Offset = "0x845F24")]
		get
		{
			return default;
		}
		[Token(Token = "0x60024A8")]
		[Address(RVA = "0xA2145C", Offset = "0xA2145C", VA = "0xA2145C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845F34", Offset = "0x845F34")]
		set
		{
		}
	}

	[Token(Token = "0x600248D")]
	[Address(RVA = "0xA200B0", Offset = "0xA200B0", VA = "0xA200B0")]
	public RequestParameter(string requestUrl)
	{
	}

	[Token(Token = "0x60024A9")]
	[Address(RVA = "0xA21468", Offset = "0xA21468", VA = "0xA21468")]
	public void AddToUrl(string key, object value)
	{
	}

	[Token(Token = "0x60024AA")]
	[Address(RVA = "0xA21544", Offset = "0xA21544", VA = "0xA21544")]
	public void SetUrl(object obj)
	{
	}

	[Token(Token = "0x60024AB")]
	[Address(RVA = "0xA215C4", Offset = "0xA215C4", VA = "0xA215C4")]
	public void SetUrl(Dictionary<string, object> dict)
	{
	}

	[Token(Token = "0x60024AC")]
	[Address(RVA = "0xA215CC", Offset = "0xA215CC", VA = "0xA215CC")]
	public object GetUrlValue(string key)
	{
		return null;
	}

	[Token(Token = "0x60024AD")]
	[Address(RVA = "0xA21674", Offset = "0xA21674", VA = "0xA21674")]
	public bool IsUrlContains(string key)
	{
		return default;
	}

	[Token(Token = "0x60024AE")]
	[Address(RVA = "0xA216E0", Offset = "0xA216E0", VA = "0xA216E0")]
	public string GetUrlWithValue()
	{
		return null;
	}

	[Token(Token = "0x60024AF")]
	[Address(RVA = "0xA21B7C", Offset = "0xA21B7C", VA = "0xA21B7C")]
	public void AddToBody(string key, object value)
	{
	}

	[Token(Token = "0x60024B0")]
	[Address(RVA = "0xA203A0", Offset = "0xA203A0", VA = "0xA203A0")]
	public void SetBody(object obj)
	{
	}

	[Token(Token = "0x60024B1")]
	[Address(RVA = "0xA202B0", Offset = "0xA202B0", VA = "0xA202B0")]
	public void SetBody(Dictionary<string, object> dict)
	{
	}

	[Token(Token = "0x60024B2")]
	[Address(RVA = "0xA21C58", Offset = "0xA21C58", VA = "0xA21C58")]
	public void SetListBody(object obj)
	{
	}

	[Token(Token = "0x60024B3")]
	[Address(RVA = "0xA21C60", Offset = "0xA21C60", VA = "0xA21C60")]
	public object GetBodyValue(string key)
	{
		return null;
	}

	[Token(Token = "0x60024B4")]
	[Address(RVA = "0xA21D08", Offset = "0xA21D08", VA = "0xA21D08")]
	public bool IsBodyEmpty()
	{
		return default;
	}

	[Token(Token = "0x60024B5")]
	[Address(RVA = "0xA21D70", Offset = "0xA21D70", VA = "0xA21D70")]
	public bool IsBodyContains(string key)
	{
		return default;
	}

	[Token(Token = "0x60024B6")]
	[Address(RVA = "0xA21DDC", Offset = "0xA21DDC", VA = "0xA21DDC")]
	public Dictionary<string, object> GetBodyDictionnary()
	{
		return null;
	}

	[Token(Token = "0x60024B7")]
	[Address(RVA = "0xA21DE4", Offset = "0xA21DE4", VA = "0xA21DE4")]
	public void AddToHeader(string key, object value)
	{
	}

	[Token(Token = "0x60024B8")]
	[Address(RVA = "0xA217A8", Offset = "0xA217A8", VA = "0xA217A8")]
	private string ConstructFormParam(Dictionary<string, object> param)
	{
		return null;
	}

	[Token(Token = "0x60024B9")]
	[Address(RVA = "0xA21EC0", Offset = "0xA21EC0", VA = "0xA21EC0")]
	private string ConstructJsonParam(Dictionary<string, object> param)
	{
		return null;
	}

	[Token(Token = "0x60024BA")]
	[Address(RVA = "0xA21F2C", Offset = "0xA21F2C", VA = "0xA21F2C")]
	private string ConstructListJsonParam(object param)
	{
		return null;
	}

	[Token(Token = "0x60024BB")]
	[Address(RVA = "0xA21F38", Offset = "0xA21F38", VA = "0xA21F38")]
	private Dictionary<string, string> ConstructHeader(string cookie, [Optional] string apiKey)
	{
		return null;
	}

	[Token(Token = "0x60024BC")]
	[Address(RVA = "0xA22244", Offset = "0xA22244", VA = "0xA22244")]
	public Dictionary<string, object> ConstructHeaderForBatch(string cookie)
	{
		return null;
	}

	[Token(Token = "0x60024BD")]
	[Address(RVA = "0xA22534", Offset = "0xA22534", VA = "0xA22534")]
	public void SetupGetRequest(string baseUrl, string cookie, [Optional] string apiKey)
	{
	}

	[Token(Token = "0x60024BE")]
	[Address(RVA = "0xA226D8", Offset = "0xA226D8", VA = "0xA226D8")]
	public void SetupPostRequest(string baseUrl, string cookie, [Optional] string apiKey)
	{
	}

	[Token(Token = "0x60024BF")]
	[Address(RVA = "0xA22998", Offset = "0xA22998", VA = "0xA22998", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x60024C0")]
	[Address(RVA = "0xA22D38", Offset = "0xA22D38", VA = "0xA22D38")]
	private string GetHeaderStr(Dictionary<string, string> header)
	{
		return null;
	}
}
