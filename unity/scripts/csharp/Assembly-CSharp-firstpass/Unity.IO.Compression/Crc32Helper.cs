using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x200005B")]
internal static class Crc32Helper
{
	[Token(Token = "0x40000D0")]
	[FieldOffset(Offset = "0x0")]
	private static readonly uint[] crcTable;

	[Token(Token = "0x600023B")]
	[Address(RVA = "0x19B9250", Offset = "0x19B9250", VA = "0x19B9250")]
	public static uint UpdateCrc32(uint crc32, byte[] buffer, int offset, int length)
	{
		return default;
	}
}
