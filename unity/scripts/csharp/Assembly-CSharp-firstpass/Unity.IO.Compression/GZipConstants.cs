using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x200006D")]
internal static class GZipConstants
{
	[Token(Token = "0x400014A")]
	internal const int CompressionLevel_3 = 3;

	[Token(Token = "0x400014B")]
	internal const int CompressionLevel_10 = 10;

	[Token(Token = "0x400014C")]
	internal const long FileLengthModulo = 4294967296L;

	[Token(Token = "0x400014D")]
	internal const byte ID1 = 31;

	[Token(Token = "0x400014E")]
	internal const byte ID2 = 139;

	[Token(Token = "0x400014F")]
	internal const byte Deflate = 8;

	[Token(Token = "0x4000150")]
	internal const int Xfl_HeaderPos = 8;

	[Token(Token = "0x4000151")]
	internal const byte Xfl_FastestAlgorithm = 4;

	[Token(Token = "0x4000152")]
	internal const byte Xfl_MaxCompressionSlowestAlgorithm = 2;
}
