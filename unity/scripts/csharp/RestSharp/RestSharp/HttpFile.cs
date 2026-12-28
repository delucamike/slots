using System;
using System.IO;
using Il2CppDummyDll;

namespace RestSharp;

[Token(Token = "0x200000E")]
public class HttpFile
{
	[Token(Token = "0x1700003F")]
	[field: Token(Token = "0x4000063")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8135CC", Offset = "0x8135CC")]
	public long ContentLength
	{
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0x17471A4", Offset = "0x17471A4", VA = "0x17471A4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81361C", Offset = "0x81361C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60000B6")]
		[Address(RVA = "0x1747620", Offset = "0x1747620", VA = "0x1747620")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81362C", Offset = "0x81362C")]
		set
		{
		}
	}

	[Token(Token = "0x17000040")]
	[field: Token(Token = "0x4000064")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8135DC", Offset = "0x8135DC")]
	public Action<Stream> Writer
	{
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0x1746E0C", Offset = "0x1746E0C", VA = "0x1746E0C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81363C", Offset = "0x81363C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0x1747628", Offset = "0x1747628", VA = "0x1747628")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81364C", Offset = "0x81364C")]
		set
		{
		}
	}

	[Token(Token = "0x17000041")]
	[field: Token(Token = "0x4000065")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8135EC", Offset = "0x8135EC")]
	public string FileName
	{
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0x17467A4", Offset = "0x17467A4", VA = "0x17467A4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81365C", Offset = "0x81365C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0x1747630", Offset = "0x1747630", VA = "0x1747630")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81366C", Offset = "0x81366C")]
		set
		{
		}
	}

	[Token(Token = "0x17000042")]
	[field: Token(Token = "0x4000066")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8135FC", Offset = "0x8135FC")]
	public string ContentType
	{
		[Token(Token = "0x60000BB")]
		[Address(RVA = "0x17467AC", Offset = "0x17467AC", VA = "0x17467AC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81367C", Offset = "0x81367C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60000BC")]
		[Address(RVA = "0x1747638", Offset = "0x1747638", VA = "0x1747638")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81368C", Offset = "0x81368C")]
		set
		{
		}
	}

	[Token(Token = "0x17000043")]
	[field: Token(Token = "0x4000067")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81360C", Offset = "0x81360C")]
	public string Name
	{
		[Token(Token = "0x60000BD")]
		[Address(RVA = "0x174679C", Offset = "0x174679C", VA = "0x174679C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81369C", Offset = "0x81369C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0x1747640", Offset = "0x1747640", VA = "0x1747640")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8136AC", Offset = "0x8136AC")]
		set
		{
		}
	}

	[Token(Token = "0x60000BF")]
	[Address(RVA = "0x1747648", Offset = "0x1747648", VA = "0x1747648")]
	public HttpFile()
	{
	}
}
