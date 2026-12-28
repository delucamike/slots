using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x200006E")]
internal class GZipFormatter : IFileFormatWriter
{
	[Token(Token = "0x4000153")]
	[FieldOffset(Offset = "0x10")]
	private byte[] headerBytes;

	[Token(Token = "0x4000154")]
	[FieldOffset(Offset = "0x18")]
	private uint _crc32;

	[Token(Token = "0x4000155")]
	[FieldOffset(Offset = "0x20")]
	private long _inputStreamSizeModulo;

	[Token(Token = "0x60002C9")]
	[Address(RVA = "0x19BED68", Offset = "0x19BED68", VA = "0x19BED68")]
	internal GZipFormatter()
	{
	}

	[Token(Token = "0x60002CA")]
	[Address(RVA = "0x19BED70", Offset = "0x19BED70", VA = "0x19BED70")]
	internal GZipFormatter(int compressionLevel)
	{
	}

	[Token(Token = "0x60002CB")]
	[Address(RVA = "0x19BEE40", Offset = "0x19BEE40", VA = "0x19BEE40", Slot = "4")]
	public byte[] GetHeader()
	{
		return null;
	}

	[Token(Token = "0x60002CC")]
	[Address(RVA = "0x19BEE48", Offset = "0x19BEE48", VA = "0x19BEE48", Slot = "5")]
	public void UpdateWithBytesRead(byte[] buffer, int offset, int bytesToCopy)
	{
	}

	[Token(Token = "0x60002CD")]
	[Address(RVA = "0x19BEF10", Offset = "0x19BEF10", VA = "0x19BEF10", Slot = "6")]
	public byte[] GetFooter()
	{
		return null;
	}

	[Token(Token = "0x60002CE")]
	[Address(RVA = "0x19BEF98", Offset = "0x19BEF98", VA = "0x19BEF98")]
	internal void WriteUInt32(byte[] b, uint value, int startIndex)
	{
	}
}
