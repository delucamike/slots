using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x2000065")]
internal static class FastEncoderStatics
{
	[Token(Token = "0x4000106")]
	[FieldOffset(Offset = "0x0")]
	internal static readonly byte[] FastEncoderTreeStructureData;

	[Token(Token = "0x4000107")]
	[FieldOffset(Offset = "0x8")]
	internal static readonly byte[] BFinalFastEncoderTreeStructureData;

	[Token(Token = "0x4000108")]
	[FieldOffset(Offset = "0x10")]
	internal static readonly uint[] FastEncoderLiteralCodeInfo;

	[Token(Token = "0x4000109")]
	[FieldOffset(Offset = "0x18")]
	internal static readonly uint[] FastEncoderDistanceCodeInfo;

	[Token(Token = "0x400010A")]
	[FieldOffset(Offset = "0x20")]
	internal static readonly uint[] BitMask;

	[Token(Token = "0x400010B")]
	[FieldOffset(Offset = "0x28")]
	internal static readonly byte[] ExtraLengthBits;

	[Token(Token = "0x400010C")]
	[FieldOffset(Offset = "0x30")]
	internal static readonly byte[] ExtraDistanceBits;

	[Token(Token = "0x400010D")]
	internal const int NumChars = 256;

	[Token(Token = "0x400010E")]
	internal const int NumLengthBaseCodes = 29;

	[Token(Token = "0x400010F")]
	internal const int NumDistBaseCodes = 30;

	[Token(Token = "0x4000110")]
	internal const uint FastEncoderPostTreeBitBuf = 34u;

	[Token(Token = "0x4000111")]
	internal const int FastEncoderPostTreeBitCount = 9;

	[Token(Token = "0x4000112")]
	internal const uint NoCompressionHeader = 0u;

	[Token(Token = "0x4000113")]
	internal const int NoCompressionHeaderBitCount = 3;

	[Token(Token = "0x4000114")]
	internal const uint BFinalNoCompressionHeader = 1u;

	[Token(Token = "0x4000115")]
	internal const int BFinalNoCompressionHeaderBitCount = 3;

	[Token(Token = "0x4000116")]
	internal const int MaxCodeLen = 16;

	[Token(Token = "0x4000117")]
	[FieldOffset(Offset = "0x38")]
	private static byte[] distLookup;

	[Token(Token = "0x6000296")]
	[Address(RVA = "0x19BD97C", Offset = "0x19BD97C", VA = "0x19BD97C")]
	static FastEncoderStatics()
	{
	}

	[Token(Token = "0x6000297")]
	[Address(RVA = "0x19BD8CC", Offset = "0x19BD8CC", VA = "0x19BD8CC")]
	internal static int GetSlot(int pos)
	{
		return default;
	}

	[Token(Token = "0x6000298")]
	[Address(RVA = "0x19BDD48", Offset = "0x19BDD48", VA = "0x19BDD48")]
	public static uint BitReverse(uint code, int length)
	{
		return default;
	}
}
