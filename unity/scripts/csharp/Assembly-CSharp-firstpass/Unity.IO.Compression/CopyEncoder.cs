using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x200005A")]
internal class CopyEncoder
{
	[Token(Token = "0x40000CE")]
	private const int PaddingSize = 5;

	[Token(Token = "0x40000CF")]
	private const int MaxUncompressedBlockSize = 65536;

	[Token(Token = "0x6000238")]
	[Address(RVA = "0x19B8DB8", Offset = "0x19B8DB8", VA = "0x19B8DB8")]
	public CopyEncoder()
	{
	}

	[Token(Token = "0x6000239")]
	[Address(RVA = "0x19B8DC0", Offset = "0x19B8DC0", VA = "0x19B8DC0")]
	public void GetBlock(DeflateInput input, OutputBuffer output, bool isFinal)
	{
	}

	[Token(Token = "0x600023A")]
	[Address(RVA = "0x19B90E4", Offset = "0x19B90E4", VA = "0x19B90E4")]
	private void WriteLenNLen(ushort len, OutputBuffer output)
	{
	}
}
