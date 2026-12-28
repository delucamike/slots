using System;
using System.IO;
using System.Text;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Bson;

[Token(Token = "0x20008B3")]
internal class BsonBinaryWriter
{
	[Token(Token = "0x4002C07")]
	[FieldOffset(Offset = "0x0")]
	private static readonly Encoding Encoding;

	[Token(Token = "0x4002C08")]
	[FieldOffset(Offset = "0x10")]
	private readonly BinaryWriter _writer;

	[Token(Token = "0x4002C09")]
	[FieldOffset(Offset = "0x18")]
	private byte[] _largeByteBuffer;

	[Token(Token = "0x4002C0A")]
	[FieldOffset(Offset = "0x20")]
	private int _maxChars;

	[Token(Token = "0x17000623")]
	[field: Token(Token = "0x4002C0B")]
	[field: FieldOffset(Offset = "0x24")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855658", Offset = "0x855658")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x855658", Offset = "0x855658")]
	public DateTimeKind DateTimeKindHandling
	{
		[Token(Token = "0x60034C8")]
		[Address(RVA = "0xAE6DE8", Offset = "0xAE6DE8", VA = "0xAE6DE8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855694", Offset = "0x855694")]
		get
		{
			return default;
		}
		[Token(Token = "0x60034C9")]
		[Address(RVA = "0xAE6DE0", Offset = "0xAE6DE0", VA = "0xAE6DE0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8556A4", Offset = "0x8556A4")]
		set
		{
		}
	}

	[Token(Token = "0x60034C7")]
	[Address(RVA = "0xAE6D5C", Offset = "0xAE6D5C", VA = "0xAE6D5C")]
	public BsonBinaryWriter(Stream stream)
	{
	}

	[Token(Token = "0x60034CA")]
	[Address(RVA = "0xAE6DF0", Offset = "0xAE6DF0", VA = "0xAE6DF0")]
	public void Flush()
	{
	}

	[Token(Token = "0x60034CB")]
	[Address(RVA = "0xAE6E20", Offset = "0xAE6E20", VA = "0xAE6E20")]
	public void Close()
	{
	}

	[Token(Token = "0x60034CC")]
	[Address(RVA = "0xAE6E50", Offset = "0xAE6E50", VA = "0xAE6E50")]
	public void WriteToken(BsonToken t)
	{
	}

	[Token(Token = "0x60034CD")]
	[Address(RVA = "0xAE799C", Offset = "0xAE799C", VA = "0xAE799C")]
	private void WriteTokenInternal(BsonToken t)
	{
	}

	[Token(Token = "0x60034CE")]
	[Address(RVA = "0xAE8F34", Offset = "0xAE8F34", VA = "0xAE8F34")]
	private void WriteString(string s, int byteCount, int? calculatedlengthPrefix)
	{
	}

	[Token(Token = "0x60034CF")]
	[Address(RVA = "0xAE9204", Offset = "0xAE9204", VA = "0xAE9204")]
	private int CalculateSize(int stringByteCount)
	{
		return default;
	}

	[Token(Token = "0x60034D0")]
	[Address(RVA = "0xAE920C", Offset = "0xAE920C", VA = "0xAE920C")]
	private int CalculateSizeWithLength(int stringByteCount, bool includeSize)
	{
		return default;
	}

	[Token(Token = "0x60034D1")]
	[Address(RVA = "0xAE6E7C", Offset = "0xAE6E7C", VA = "0xAE6E7C")]
	private int CalculateSize(BsonToken t)
	{
		return default;
	}
}
