using System;
using System.Collections.Generic;
using System.Net;
using Il2CppDummyDll;

namespace RestSharp;

[Token(Token = "0x2000017")]
public interface IRestResponse
{
	[Token(Token = "0x1700006C")]
	IRestRequest Request
	{
		[Token(Token = "0x60000F8")]
		get;
		[Token(Token = "0x60000F9")]
		set;
	}

	[Token(Token = "0x1700006D")]
	string Content
	{
		[Token(Token = "0x60000FA")]
		get;
	}

	[Token(Token = "0x1700006E")]
	HttpStatusCode StatusCode
	{
		[Token(Token = "0x60000FB")]
		get;
	}

	[Token(Token = "0x1700006F")]
	IList<Parameter> Headers
	{
		[Token(Token = "0x60000FC")]
		get;
	}

	[Token(Token = "0x17000070")]
	ResponseStatus ResponseStatus
	{
		[Token(Token = "0x60000FD")]
		set;
	}

	[Token(Token = "0x17000071")]
	string ErrorMessage
	{
		[Token(Token = "0x60000FE")]
		get;
		[Token(Token = "0x60000FF")]
		set;
	}

	[Token(Token = "0x17000072")]
	Exception ErrorException
	{
		[Token(Token = "0x6000100")]
		set;
	}
}
