using System.IO;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x200094C")]
internal class Base64Encoder
{
	[Token(Token = "0x4002E81")]
	private const int Base64LineSize = 76;

	[Token(Token = "0x4002E82")]
	private const int LineSizeInBytes = 57;

	[Token(Token = "0x4002E83")]
	[FieldOffset(Offset = "0x10")]
	private readonly char[] _charsLine;

	[Token(Token = "0x4002E84")]
	[FieldOffset(Offset = "0x18")]
	private readonly TextWriter _writer;

	[Token(Token = "0x4002E85")]
	[FieldOffset(Offset = "0x20")]
	private byte[] _leftOverBytes;

	[Token(Token = "0x4002E86")]
	[FieldOffset(Offset = "0x28")]
	private int _leftOverBytesCount;

	[Token(Token = "0x6003BE7")]
	[Address(RVA = "0xBBD1BC", Offset = "0xBBD1BC", VA = "0xBBD1BC")]
	public Base64Encoder(TextWriter writer)
	{
	}

	[Token(Token = "0x6003BE8")]
	[Address(RVA = "0xBBD250", Offset = "0xBBD250", VA = "0xBBD250")]
	public void Encode(byte[] buffer, int index, int count)
	{
	}

	[Token(Token = "0x6003BE9")]
	[Address(RVA = "0xBBD654", Offset = "0xBBD654", VA = "0xBBD654")]
	public void Flush()
	{
	}

	[Token(Token = "0x6003BEA")]
	[Address(RVA = "0xBBD600", Offset = "0xBBD600", VA = "0xBBD600")]
	private void WriteChars(char[] chars, int index, int count)
	{
	}
}
