using System;
using System.IO;
using Il2CppDummyDll;

namespace RestSharp;

[Token(Token = "0x200000C")]
public class FileParameter
{
	[Token(Token = "0x1700003A")]
	[field: Token(Token = "0x400005D")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8134CC", Offset = "0x8134CC")]
	public long ContentLength
	{
		[Token(Token = "0x60000A8")]
		[Address(RVA = "0x1742884", Offset = "0x1742884", VA = "0x1742884")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81351C", Offset = "0x81351C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0x174286C", Offset = "0x174286C", VA = "0x174286C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81352C", Offset = "0x81352C")]
		set
		{
		}
	}

	[Token(Token = "0x1700003B")]
	[field: Token(Token = "0x400005E")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8134DC", Offset = "0x8134DC")]
	public Action<Stream> Writer
	{
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x174288C", Offset = "0x174288C", VA = "0x174288C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81353C", Offset = "0x81353C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x1742854", Offset = "0x1742854", VA = "0x1742854")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81354C", Offset = "0x81354C")]
		set
		{
		}
	}

	[Token(Token = "0x1700003C")]
	[field: Token(Token = "0x400005F")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8134EC", Offset = "0x8134EC")]
	public string FileName
	{
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x1742894", Offset = "0x1742894", VA = "0x1742894")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81355C", Offset = "0x81355C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x174285C", Offset = "0x174285C", VA = "0x174285C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81356C", Offset = "0x81356C")]
		set
		{
		}
	}

	[Token(Token = "0x1700003D")]
	[field: Token(Token = "0x4000060")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8134FC", Offset = "0x8134FC")]
	public string ContentType
	{
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x174289C", Offset = "0x174289C", VA = "0x174289C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81357C", Offset = "0x81357C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x1742864", Offset = "0x1742864", VA = "0x1742864")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81358C", Offset = "0x81358C")]
		set
		{
		}
	}

	[Token(Token = "0x1700003E")]
	[field: Token(Token = "0x4000061")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81350C", Offset = "0x81350C")]
	public string Name
	{
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x17428A4", Offset = "0x17428A4", VA = "0x17428A4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81359C", Offset = "0x81359C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x1742874", Offset = "0x1742874", VA = "0x1742874")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8135AC", Offset = "0x8135AC")]
		set
		{
		}
	}

	[Token(Token = "0x60000A6")]
	[Address(RVA = "0x17426F4", Offset = "0x17426F4", VA = "0x17426F4")]
	public static FileParameter Create(string name, byte[] data, string filename, string contentType)
	{
		return null;
	}

	[Token(Token = "0x60000A7")]
	[Address(RVA = "0x174287C", Offset = "0x174287C", VA = "0x174287C")]
	public static FileParameter Create(string name, byte[] data, string filename)
	{
		return null;
	}

	[Token(Token = "0x60000B2")]
	[Address(RVA = "0x174284C", Offset = "0x174284C", VA = "0x174284C")]
	public FileParameter()
	{
	}
}
