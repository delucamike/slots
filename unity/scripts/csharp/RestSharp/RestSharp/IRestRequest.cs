using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Il2CppDummyDll;

namespace RestSharp;

[Token(Token = "0x2000016")]
public interface IRestRequest
{
	[Token(Token = "0x17000062")]
	bool AlwaysMultipartFormData
	{
		[Token(Token = "0x60000EB")]
		get;
	}

	[Token(Token = "0x17000063")]
	Action<Stream> ResponseWriter
	{
		[Token(Token = "0x60000EC")]
		get;
	}

	[Token(Token = "0x17000064")]
	List<Parameter> Parameters
	{
		[Token(Token = "0x60000ED")]
		get;
	}

	[Token(Token = "0x17000065")]
	List<FileParameter> Files
	{
		[Token(Token = "0x60000EE")]
		get;
	}

	[Token(Token = "0x17000066")]
	Method Method
	{
		[Token(Token = "0x60000EF")]
		get;
	}

	[Token(Token = "0x17000067")]
	string Resource
	{
		[Token(Token = "0x60000F0")]
		get;
	}

	[Token(Token = "0x17000068")]
	ICredentials Credentials
	{
		[Token(Token = "0x60000F1")]
		get;
	}

	[Token(Token = "0x17000069")]
	int Timeout
	{
		[Token(Token = "0x60000F2")]
		get;
	}

	[Token(Token = "0x1700006A")]
	int ReadWriteTimeout
	{
		[Token(Token = "0x60000F3")]
		get;
	}

	[Token(Token = "0x1700006B")]
	bool UseDefaultCredentials
	{
		[Token(Token = "0x60000F4")]
		get;
	}

	[Token(Token = "0x60000F5")]
	IRestRequest AddParameter(Parameter p);

	[Token(Token = "0x60000F6")]
	IRestRequest AddParameter(string name, object value, ParameterType type);

	[Token(Token = "0x60000F7")]
	void IncreaseNumAttempts();
}
