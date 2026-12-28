using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x200006F")]
internal class HuffmanTree
{
	[Token(Token = "0x4000156")]
	internal const int MaxLiteralTreeElements = 288;

	[Token(Token = "0x4000157")]
	internal const int MaxDistTreeElements = 32;

	[Token(Token = "0x4000158")]
	internal const int EndOfBlockCode = 256;

	[Token(Token = "0x4000159")]
	internal const int NumberOfCodeLengthTreeElements = 19;

	[Token(Token = "0x400015A")]
	[FieldOffset(Offset = "0x10")]
	private int tableBits;

	[Token(Token = "0x400015B")]
	[FieldOffset(Offset = "0x18")]
	private short[] table;

	[Token(Token = "0x400015C")]
	[FieldOffset(Offset = "0x20")]
	private short[] left;

	[Token(Token = "0x400015D")]
	[FieldOffset(Offset = "0x28")]
	private short[] right;

	[Token(Token = "0x400015E")]
	[FieldOffset(Offset = "0x30")]
	private byte[] codeLengthArray;

	[Token(Token = "0x400015F")]
	[FieldOffset(Offset = "0x38")]
	private int tableMask;

	[Token(Token = "0x4000160")]
	[FieldOffset(Offset = "0x0")]
	private static HuffmanTree staticLiteralLengthTree;

	[Token(Token = "0x4000161")]
	[FieldOffset(Offset = "0x8")]
	private static HuffmanTree staticDistanceTree;

	[Token(Token = "0x17000073")]
	public static HuffmanTree StaticLiteralLengthTree
	{
		[Token(Token = "0x60002D1")]
		[Address(RVA = "0x19C00D0", Offset = "0x19C00D0", VA = "0x19C00D0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000074")]
	public static HuffmanTree StaticDistanceTree
	{
		[Token(Token = "0x60002D2")]
		[Address(RVA = "0x19C0138", Offset = "0x19C0138", VA = "0x19C0138")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60002CF")]
	[Address(RVA = "0x19BFA70", Offset = "0x19BFA70", VA = "0x19BFA70")]
	static HuffmanTree()
	{
	}

	[Token(Token = "0x60002D0")]
	[Address(RVA = "0x19BFC64", Offset = "0x19BFC64", VA = "0x19BFC64")]
	public HuffmanTree(byte[] codeLengths)
	{
	}

	[Token(Token = "0x60002D3")]
	[Address(RVA = "0x19BFB14", Offset = "0x19BFB14", VA = "0x19BFB14")]
	private static byte[] GetStaticLiteralTreeLength()
	{
		return null;
	}

	[Token(Token = "0x60002D4")]
	[Address(RVA = "0x19BFCC4", Offset = "0x19BFCC4", VA = "0x19BFCC4")]
	private static byte[] GetStaticDistanceTreeLength()
	{
		return null;
	}

	[Token(Token = "0x60002D5")]
	[Address(RVA = "0x19C01A0", Offset = "0x19C01A0", VA = "0x19C01A0")]
	private uint[] CalculateHuffmanCode()
	{
		return null;
	}

	[Token(Token = "0x60002D6")]
	[Address(RVA = "0x19BFD6C", Offset = "0x19BFD6C", VA = "0x19BFD6C")]
	private void CreateTable()
	{
	}

	[Token(Token = "0x60002D7")]
	[Address(RVA = "0x19C0488", Offset = "0x19C0488", VA = "0x19C0488")]
	public int GetNextSymbol(InputBuffer input)
	{
		return default;
	}
}
