using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using RestSharp;

namespace IO.Swagger.Client;

[Token(Token = "0x20007EB")]
public class ApiClient
{
	[Token(Token = "0x4002875")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private readonly Dictionary<string, string> _defaultHeaderMap;

	[Token(Token = "0x170004A6")]
	[field: Token(Token = "0x4002876")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BA34", Offset = "0x84BA34")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84BA34", Offset = "0x84BA34")]
	public string BasePath
	{
		[Token(Token = "0x6002CF4")]
		[Address(RVA = "0x900424", Offset = "0x900424", VA = "0x900424")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BAAC", Offset = "0x84BAAC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002CF5")]
		[Address(RVA = "0x9003F4", Offset = "0x9003F4", VA = "0x9003F4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BABC", Offset = "0x84BABC")]
		set
		{
		}
	}

	[Token(Token = "0x170004A7")]
	[field: Token(Token = "0x4002877")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BA70", Offset = "0x84BA70")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84BA70", Offset = "0x84BA70")]
	public RestClient RestClient
	{
		[Token(Token = "0x6002CF6")]
		[Address(RVA = "0x9020E0", Offset = "0x9020E0", VA = "0x9020E0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BACC", Offset = "0x84BACC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002CF7")]
		[Address(RVA = "0x9020D8", Offset = "0x9020D8", VA = "0x9020D8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BADC", Offset = "0x84BADC")]
		set
		{
		}
	}

	[Token(Token = "0x170004A8")]
	public Dictionary<string, string> DefaultHeader
	{
		[Token(Token = "0x6002CF8")]
		[Address(RVA = "0x9020E8", Offset = "0x9020E8", VA = "0x9020E8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002CF3")]
	[Address(RVA = "0x900318", Offset = "0x900318", VA = "0x900318")]
	public ApiClient(string basePath = "https://localhost:8080")
	{
	}

	[Token(Token = "0x6002CF9")]
	[Address(RVA = "0x900E0C", Offset = "0x900E0C", VA = "0x900E0C")]
	public object CallApi(string path, Method method, Dictionary<string, string> queryParams, string postBody, Dictionary<string, string> headerParams, Dictionary<string, string> formParams, Dictionary<string, FileParameter> fileParams, string[] authSettings)
	{
		return null;
	}

	[Token(Token = "0x6002CFA")]
	[Address(RVA = "0x90214C", Offset = "0x90214C", VA = "0x90214C")]
	public void AddDefaultHeader(string key, string value)
	{
	}

	[Token(Token = "0x6002CFB")]
	[Address(RVA = "0x9021C0", Offset = "0x9021C0", VA = "0x9021C0")]
	public string EscapeString(string str)
	{
		return null;
	}

	[Token(Token = "0x6002CFC")]
	[Address(RVA = "0x9021CC", Offset = "0x9021CC", VA = "0x9021CC")]
	public FileParameter ParameterToFile(string name, Stream stream)
	{
		return null;
	}

	[Token(Token = "0x6002CFD")]
	[Address(RVA = "0x900CA0", Offset = "0x900CA0", VA = "0x900CA0")]
	public string ParameterToString(object obj)
	{
		return null;
	}

	[Token(Token = "0x6002CFE")]
	[Address(RVA = "0x9012C4", Offset = "0x9012C4", VA = "0x9012C4")]
	public object Deserialize(string content, Type type, [Optional] IList<Parameter> headers)
	{
		return null;
	}

	[Token(Token = "0x6002CFF")]
	[Address(RVA = "0x902530", Offset = "0x902530", VA = "0x902530")]
	public string Serialize(object obj)
	{
		return null;
	}

	[Token(Token = "0x6002D00")]
	[Address(RVA = "0x90267C", Offset = "0x90267C", VA = "0x90267C")]
	public string GetApiKeyWithPrefix(string apiKeyIdentifier)
	{
		return null;
	}

	[Token(Token = "0x6002D01")]
	[Address(RVA = "0x9020F0", Offset = "0x9020F0", VA = "0x9020F0")]
	public void UpdateParamsForAuth(Dictionary<string, string> queryParams, Dictionary<string, string> headerParams, string[] authSettings)
	{
	}

	[Token(Token = "0x6002D02")]
	[Address(RVA = "0x9027D8", Offset = "0x9027D8", VA = "0x9027D8")]
	public static string Base64Encode(string text)
	{
		return null;
	}

	[Token(Token = "0x6002D03")]
	[Address(RVA = "0x9024B4", Offset = "0x9024B4", VA = "0x9024B4")]
	public static object ConvertType(object source, Type dest)
	{
		return null;
	}
}
