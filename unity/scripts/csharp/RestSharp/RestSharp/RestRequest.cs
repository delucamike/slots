using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Il2CppDummyDll;
using RestSharp.Serializers;

namespace RestSharp;

[Token(Token = "0x200001E")]
public class RestRequest : IRestRequest
{
	[Token(Token = "0x17000098")]
	[field: Token(Token = "0x40000A3")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813DAC", Offset = "0x813DAC")]
	public bool AlwaysMultipartFormData
	{
		[Token(Token = "0x6000158")]
		[Address(RVA = "0x174D8E4", Offset = "0x174D8E4", VA = "0x174D8E4", Slot = "4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813E9C", Offset = "0x813E9C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000099")]
	[field: Token(Token = "0x40000A4")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813DBC", Offset = "0x813DBC")]
	public ISerializer JsonSerializer
	{
		[Token(Token = "0x6000159")]
		[Address(RVA = "0x174D8EC", Offset = "0x174D8EC", VA = "0x174D8EC", Slot = "17")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813EAC", Offset = "0x813EAC")]
		set
		{
		}
	}

	[Token(Token = "0x1700009A")]
	[field: Token(Token = "0x40000A5")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813DCC", Offset = "0x813DCC")]
	public ISerializer XmlSerializer
	{
		[Token(Token = "0x600015A")]
		[Address(RVA = "0x174D8F4", Offset = "0x174D8F4", VA = "0x174D8F4", Slot = "18")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813EBC", Offset = "0x813EBC")]
		set
		{
		}
	}

	[Token(Token = "0x1700009B")]
	[field: Token(Token = "0x40000A6")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813DDC", Offset = "0x813DDC")]
	public Action<Stream> ResponseWriter
	{
		[Token(Token = "0x600015B")]
		[Address(RVA = "0x174D8FC", Offset = "0x174D8FC", VA = "0x174D8FC", Slot = "5")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813ECC", Offset = "0x813ECC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700009C")]
	[field: Token(Token = "0x40000A7")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813DEC", Offset = "0x813DEC")]
	public bool UseDefaultCredentials
	{
		[Token(Token = "0x600015C")]
		[Address(RVA = "0x174D904", Offset = "0x174D904", VA = "0x174D904", Slot = "13")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813EDC", Offset = "0x813EDC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700009D")]
	[field: Token(Token = "0x40000A8")]
	[field: FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813DFC", Offset = "0x813DFC")]
	public List<Parameter> Parameters
	{
		[Token(Token = "0x6000162")]
		[Address(RVA = "0x174DC30", Offset = "0x174DC30", VA = "0x174DC30", Slot = "6")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813EEC", Offset = "0x813EEC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000163")]
		[Address(RVA = "0x174DAAC", Offset = "0x174DAAC", VA = "0x174DAAC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813EFC", Offset = "0x813EFC")]
		private set
		{
		}
	}

	[Token(Token = "0x1700009E")]
	[field: Token(Token = "0x40000A9")]
	[field: FieldOffset(Offset = "0x40")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813E0C", Offset = "0x813E0C")]
	public List<FileParameter> Files
	{
		[Token(Token = "0x6000164")]
		[Address(RVA = "0x174DE9C", Offset = "0x174DE9C", VA = "0x174DE9C", Slot = "7")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813F0C", Offset = "0x813F0C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000165")]
		[Address(RVA = "0x174DAB4", Offset = "0x174DAB4", VA = "0x174DAB4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813F1C", Offset = "0x813F1C")]
		private set
		{
		}
	}

	[Token(Token = "0x1700009F")]
	[field: Token(Token = "0x40000AA")]
	[field: FieldOffset(Offset = "0x48")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813E1C", Offset = "0x813E1C")]
	public Method Method
	{
		[Token(Token = "0x6000166")]
		[Address(RVA = "0x174DEA4", Offset = "0x174DEA4", VA = "0x174DEA4", Slot = "8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813F2C", Offset = "0x813F2C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000167")]
		[Address(RVA = "0x174DAA4", Offset = "0x174DAA4", VA = "0x174DAA4", Slot = "20")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813F3C", Offset = "0x813F3C")]
		set
		{
		}
	}

	[Token(Token = "0x170000A0")]
	[field: Token(Token = "0x40000AB")]
	[field: FieldOffset(Offset = "0x50")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813E2C", Offset = "0x813E2C")]
	public string Resource
	{
		[Token(Token = "0x6000168")]
		[Address(RVA = "0x174DEAC", Offset = "0x174DEAC", VA = "0x174DEAC", Slot = "9")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813F4C", Offset = "0x813F4C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000169")]
		[Address(RVA = "0x174DBB4", Offset = "0x174DBB4", VA = "0x174DBB4", Slot = "21")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813F5C", Offset = "0x813F5C")]
		set
		{
		}
	}

	[Token(Token = "0x170000A1")]
	[field: Token(Token = "0x40000AC")]
	[field: FieldOffset(Offset = "0x58")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813E3C", Offset = "0x813E3C")]
	public DataFormat RequestFormat
	{
		[Token(Token = "0x600016A")]
		[Address(RVA = "0x174DA9C", Offset = "0x174DA9C", VA = "0x174DA9C", Slot = "22")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813F6C", Offset = "0x813F6C")]
		set
		{
		}
	}

	[Token(Token = "0x170000A2")]
	[field: Token(Token = "0x40000AD")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813E4C", Offset = "0x813E4C")]
	public Action<IRestResponse> OnBeforeDeserialization
	{
		[Token(Token = "0x600016B")]
		[Address(RVA = "0x174DB74", Offset = "0x174DB74", VA = "0x174DB74", Slot = "23")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813F7C", Offset = "0x813F7C")]
		set
		{
		}
	}

	[Token(Token = "0x170000A3")]
	[field: Token(Token = "0x40000AE")]
	[field: FieldOffset(Offset = "0x68")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813E5C", Offset = "0x813E5C")]
	public ICredentials Credentials
	{
		[Token(Token = "0x600016C")]
		[Address(RVA = "0x174DEB4", Offset = "0x174DEB4", VA = "0x174DEB4", Slot = "10")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813F8C", Offset = "0x813F8C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000A4")]
	[field: Token(Token = "0x40000AF")]
	[field: FieldOffset(Offset = "0x70")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813E6C", Offset = "0x813E6C")]
	public int Timeout
	{
		[Token(Token = "0x600016D")]
		[Address(RVA = "0x174DEBC", Offset = "0x174DEBC", VA = "0x174DEBC", Slot = "11")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813F9C", Offset = "0x813F9C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000A5")]
	[field: Token(Token = "0x40000B0")]
	[field: FieldOffset(Offset = "0x74")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813E7C", Offset = "0x813E7C")]
	public int ReadWriteTimeout
	{
		[Token(Token = "0x600016E")]
		[Address(RVA = "0x174DEC4", Offset = "0x174DEC4", VA = "0x174DEC4", Slot = "12")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813FAC", Offset = "0x813FAC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000A6")]
	[field: Token(Token = "0x40000B1")]
	[field: FieldOffset(Offset = "0x78")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813E8C", Offset = "0x813E8C")]
	public int Attempts
	{
		[Token(Token = "0x6000170")]
		[Address(RVA = "0x174DEDC", Offset = "0x174DEDC", VA = "0x174DEDC", Slot = "24")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813FBC", Offset = "0x813FBC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000171")]
		[Address(RVA = "0x174DEE4", Offset = "0x174DEE4", VA = "0x174DEE4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x813FCC", Offset = "0x813FCC")]
		private set
		{
		}
	}

	[Token(Token = "0x600015D")]
	[Address(RVA = "0x174D90C", Offset = "0x174D90C", VA = "0x174D90C")]
	public RestRequest()
	{
	}

	[Token(Token = "0x600015E")]
	[Address(RVA = "0x174DB7C", Offset = "0x174DB7C", VA = "0x174DB7C")]
	public RestRequest(string resource, Method method)
	{
	}

	[Token(Token = "0x600015F")]
	[Address(RVA = "0x174DBBC", Offset = "0x174DBBC", VA = "0x174DBBC", Slot = "14")]
	public IRestRequest AddParameter(Parameter p)
	{
		return null;
	}

	[Token(Token = "0x6000160")]
	[Address(RVA = "0x174DC38", Offset = "0x174DC38", VA = "0x174DC38", Slot = "15")]
	public IRestRequest AddParameter(string name, object value, ParameterType type)
	{
		return null;
	}

	[Token(Token = "0x6000161")]
	[Address(RVA = "0x174DCE4", Offset = "0x174DCE4", VA = "0x174DCE4", Slot = "19")]
	public IRestRequest AddHeader(string name, string value)
	{
		return null;
	}

	[Token(Token = "0x600016F")]
	[Address(RVA = "0x174DECC", Offset = "0x174DECC", VA = "0x174DECC", Slot = "16")]
	public void IncreaseNumAttempts()
	{
	}
}
