using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Il2CppDummyDll;

namespace RestSharp;

[Token(Token = "0x2000011")]
public interface IHttp
{
	[Token(Token = "0x17000049")]
	Action<Stream> ResponseWriter
	{
		[Token(Token = "0x60000CC")]
		set;
	}

	[Token(Token = "0x1700004A")]
	CookieContainer CookieContainer
	{
		[Token(Token = "0x60000CD")]
		set;
	}

	[Token(Token = "0x1700004B")]
	ICredentials Credentials
	{
		[Token(Token = "0x60000CE")]
		set;
	}

	[Token(Token = "0x1700004C")]
	bool AlwaysMultipartFormData
	{
		[Token(Token = "0x60000CF")]
		set;
	}

	[Token(Token = "0x1700004D")]
	string UserAgent
	{
		[Token(Token = "0x60000D0")]
		get;
		[Token(Token = "0x60000D1")]
		set;
	}

	[Token(Token = "0x1700004E")]
	int Timeout
	{
		[Token(Token = "0x60000D2")]
		set;
	}

	[Token(Token = "0x1700004F")]
	int ReadWriteTimeout
	{
		[Token(Token = "0x60000D3")]
		set;
	}

	[Token(Token = "0x17000050")]
	bool FollowRedirects
	{
		[Token(Token = "0x60000D4")]
		set;
	}

	[Token(Token = "0x17000051")]
	bool Pipelined
	{
		[Token(Token = "0x60000D5")]
		set;
	}

	[Token(Token = "0x17000052")]
	X509CertificateCollection ClientCertificates
	{
		[Token(Token = "0x60000D6")]
		set;
	}

	[Token(Token = "0x17000053")]
	int? MaxRedirects
	{
		[Token(Token = "0x60000D7")]
		set;
	}

	[Token(Token = "0x17000054")]
	bool UseDefaultCredentials
	{
		[Token(Token = "0x60000D8")]
		set;
	}

	[Token(Token = "0x17000055")]
	Encoding Encoding
	{
		[Token(Token = "0x60000D9")]
		set;
	}

	[Token(Token = "0x17000056")]
	IList<HttpHeader> Headers
	{
		[Token(Token = "0x60000DA")]
		get;
	}

	[Token(Token = "0x17000057")]
	IList<HttpParameter> Parameters
	{
		[Token(Token = "0x60000DB")]
		get;
	}

	[Token(Token = "0x17000058")]
	IList<HttpFile> Files
	{
		[Token(Token = "0x60000DC")]
		get;
	}

	[Token(Token = "0x17000059")]
	IList<HttpCookie> Cookies
	{
		[Token(Token = "0x60000DD")]
		get;
	}

	[Token(Token = "0x1700005A")]
	string RequestBody
	{
		[Token(Token = "0x60000DE")]
		set;
	}

	[Token(Token = "0x1700005B")]
	string RequestContentType
	{
		[Token(Token = "0x60000DF")]
		set;
	}

	[Token(Token = "0x1700005C")]
	bool PreAuthenticate
	{
		[Token(Token = "0x60000E0")]
		set;
	}

	[Token(Token = "0x1700005D")]
	RequestCachePolicy CachePolicy
	{
		[Token(Token = "0x60000E1")]
		set;
	}

	[Token(Token = "0x1700005E")]
	byte[] RequestBodyBytes
	{
		[Token(Token = "0x60000E2")]
		set;
	}

	[Token(Token = "0x1700005F")]
	Uri Url
	{
		[Token(Token = "0x60000E3")]
		set;
	}

	[Token(Token = "0x17000060")]
	IWebProxy Proxy
	{
		[Token(Token = "0x60000E6")]
		set;
	}

	[Token(Token = "0x60000E4")]
	HttpResponse AsPost(string httpMethod);

	[Token(Token = "0x60000E5")]
	HttpResponse AsGet(string httpMethod);
}
