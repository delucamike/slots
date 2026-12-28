using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x2000072")]
internal enum InflaterState
{
	[Token(Token = "0x400017F")]
	ReadingHeader = 0,
	[Token(Token = "0x4000180")]
	ReadingBFinal = 2,
	[Token(Token = "0x4000181")]
	ReadingBType = 3,
	[Token(Token = "0x4000182")]
	ReadingNumLitCodes = 4,
	[Token(Token = "0x4000183")]
	ReadingNumDistCodes = 5,
	[Token(Token = "0x4000184")]
	ReadingNumCodeLengthCodes = 6,
	[Token(Token = "0x4000185")]
	ReadingCodeLengthCodes = 7,
	[Token(Token = "0x4000186")]
	ReadingTreeCodesBefore = 8,
	[Token(Token = "0x4000187")]
	ReadingTreeCodesAfter = 9,
	[Token(Token = "0x4000188")]
	DecodeTop = 10,
	[Token(Token = "0x4000189")]
	HaveInitialLength = 11,
	[Token(Token = "0x400018A")]
	HaveFullLength = 12,
	[Token(Token = "0x400018B")]
	HaveDistCode = 13,
	[Token(Token = "0x400018C")]
	UncompressedAligning = 15,
	[Token(Token = "0x400018D")]
	UncompressedByte1 = 16,
	[Token(Token = "0x400018E")]
	UncompressedByte2 = 17,
	[Token(Token = "0x400018F")]
	UncompressedByte3 = 18,
	[Token(Token = "0x4000190")]
	UncompressedByte4 = 19,
	[Token(Token = "0x4000191")]
	DecodingUncompressed = 20,
	[Token(Token = "0x4000192")]
	StartReadingFooter = 21,
	[Token(Token = "0x4000193")]
	ReadingFooter = 22,
	[Token(Token = "0x4000194")]
	VerifyingFooter = 23,
	[Token(Token = "0x4000195")]
	Done = 24
}
