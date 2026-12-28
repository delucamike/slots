using System;
using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x2000069")]
internal class GZipDecoder : IFileFormatReader
{
	[Token(Token = "0x200006A")]
	internal enum GzipHeaderState
	{
		[Token(Token = "0x4000133")]
		ReadingID1,
		[Token(Token = "0x4000134")]
		ReadingID2,
		[Token(Token = "0x4000135")]
		ReadingCM,
		[Token(Token = "0x4000136")]
		ReadingFLG,
		[Token(Token = "0x4000137")]
		ReadingMMTime,
		[Token(Token = "0x4000138")]
		ReadingXFL,
		[Token(Token = "0x4000139")]
		ReadingOS,
		[Token(Token = "0x400013A")]
		ReadingXLen1,
		[Token(Token = "0x400013B")]
		ReadingXLen2,
		[Token(Token = "0x400013C")]
		ReadingXLenData,
		[Token(Token = "0x400013D")]
		ReadingFileName,
		[Token(Token = "0x400013E")]
		ReadingComment,
		[Token(Token = "0x400013F")]
		ReadingCRC16Part1,
		[Token(Token = "0x4000140")]
		ReadingCRC16Part2,
		[Token(Token = "0x4000141")]
		Done,
		[Token(Token = "0x4000142")]
		ReadingCRC,
		[Token(Token = "0x4000143")]
		ReadingFileSize
	}

	[Token(Token = "0x200006B")]
	[Flags]
	internal enum GZipOptionalHeaderFlags
	{
		[Token(Token = "0x4000145")]
		CRCFlag = 2,
		[Token(Token = "0x4000146")]
		ExtraFieldsFlag = 4,
		[Token(Token = "0x4000147")]
		FileNameFlag = 8,
		[Token(Token = "0x4000148")]
		CommentFlag = 0x10
	}

	[Token(Token = "0x4000129")]
	[FieldOffset(Offset = "0x10")]
	private GzipHeaderState gzipHeaderSubstate;

	[Token(Token = "0x400012A")]
	[FieldOffset(Offset = "0x14")]
	private GzipHeaderState gzipFooterSubstate;

	[Token(Token = "0x400012B")]
	[FieldOffset(Offset = "0x18")]
	private int gzip_header_flag;

	[Token(Token = "0x400012C")]
	[FieldOffset(Offset = "0x1C")]
	private int gzip_header_xlen;

	[Token(Token = "0x400012D")]
	[FieldOffset(Offset = "0x20")]
	private uint expectedCrc32;

	[Token(Token = "0x400012E")]
	[FieldOffset(Offset = "0x24")]
	private uint expectedOutputStreamSizeModulo;

	[Token(Token = "0x400012F")]
	[FieldOffset(Offset = "0x28")]
	private int loopCounter;

	[Token(Token = "0x4000130")]
	[FieldOffset(Offset = "0x2C")]
	private uint actualCrc32;

	[Token(Token = "0x4000131")]
	[FieldOffset(Offset = "0x30")]
	private long actualStreamSizeModulo;

	[Token(Token = "0x60002AF")]
	[Address(RVA = "0x19BE554", Offset = "0x19BE554", VA = "0x19BE554")]
	public GZipDecoder()
	{
	}

	[Token(Token = "0x60002B0")]
	[Address(RVA = "0x19BE584", Offset = "0x19BE584", VA = "0x19BE584")]
	public void Reset()
	{
	}

	[Token(Token = "0x60002B1")]
	[Address(RVA = "0x19BE594", Offset = "0x19BE594", VA = "0x19BE594", Slot = "4")]
	public bool ReadHeader(InputBuffer input)
	{
		return default;
	}

	[Token(Token = "0x60002B2")]
	[Address(RVA = "0x19BEAA0", Offset = "0x19BEAA0", VA = "0x19BEAA0", Slot = "5")]
	public bool ReadFooter(InputBuffer input)
	{
		return default;
	}

	[Token(Token = "0x60002B3")]
	[Address(RVA = "0x19BEBF4", Offset = "0x19BEBF4", VA = "0x19BEBF4", Slot = "6")]
	public void UpdateWithBytesRead(byte[] buffer, int offset, int copied)
	{
	}

	[Token(Token = "0x60002B4")]
	[Address(RVA = "0x19BECBC", Offset = "0x19BECBC", VA = "0x19BECBC", Slot = "7")]
	public void Validate()
	{
	}
}
