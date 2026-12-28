using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x2000071")]
internal class Inflater
{
	[Token(Token = "0x4000162")]
	[FieldOffset(Offset = "0x0")]
	private static readonly byte[] extraLengthBits;

	[Token(Token = "0x4000163")]
	[FieldOffset(Offset = "0x8")]
	private static readonly int[] lengthBase;

	[Token(Token = "0x4000164")]
	[FieldOffset(Offset = "0x10")]
	private static readonly int[] distanceBasePosition;

	[Token(Token = "0x4000165")]
	[FieldOffset(Offset = "0x18")]
	private static readonly byte[] codeOrder;

	[Token(Token = "0x4000166")]
	[FieldOffset(Offset = "0x20")]
	private static readonly byte[] staticDistanceTreeTable;

	[Token(Token = "0x4000167")]
	[FieldOffset(Offset = "0x10")]
	private OutputWindow output;

	[Token(Token = "0x4000168")]
	[FieldOffset(Offset = "0x18")]
	private InputBuffer input;

	[Token(Token = "0x4000169")]
	[FieldOffset(Offset = "0x20")]
	private HuffmanTree literalLengthTree;

	[Token(Token = "0x400016A")]
	[FieldOffset(Offset = "0x28")]
	private HuffmanTree distanceTree;

	[Token(Token = "0x400016B")]
	[FieldOffset(Offset = "0x30")]
	private InflaterState state;

	[Token(Token = "0x400016C")]
	[FieldOffset(Offset = "0x34")]
	private bool hasFormatReader;

	[Token(Token = "0x400016D")]
	[FieldOffset(Offset = "0x38")]
	private int bfinal;

	[Token(Token = "0x400016E")]
	[FieldOffset(Offset = "0x3C")]
	private BlockType blockType;

	[Token(Token = "0x400016F")]
	[FieldOffset(Offset = "0x40")]
	private byte[] blockLengthBuffer;

	[Token(Token = "0x4000170")]
	[FieldOffset(Offset = "0x48")]
	private int blockLength;

	[Token(Token = "0x4000171")]
	[FieldOffset(Offset = "0x4C")]
	private int length;

	[Token(Token = "0x4000172")]
	[FieldOffset(Offset = "0x50")]
	private int distanceCode;

	[Token(Token = "0x4000173")]
	[FieldOffset(Offset = "0x54")]
	private int extraBits;

	[Token(Token = "0x4000174")]
	[FieldOffset(Offset = "0x58")]
	private int loopCounter;

	[Token(Token = "0x4000175")]
	[FieldOffset(Offset = "0x5C")]
	private int literalLengthCodeCount;

	[Token(Token = "0x4000176")]
	[FieldOffset(Offset = "0x60")]
	private int distanceCodeCount;

	[Token(Token = "0x4000177")]
	[FieldOffset(Offset = "0x64")]
	private int codeLengthCodeCount;

	[Token(Token = "0x4000178")]
	[FieldOffset(Offset = "0x68")]
	private int codeArraySize;

	[Token(Token = "0x4000179")]
	[FieldOffset(Offset = "0x6C")]
	private int lengthCode;

	[Token(Token = "0x400017A")]
	[FieldOffset(Offset = "0x70")]
	private byte[] codeList;

	[Token(Token = "0x400017B")]
	[FieldOffset(Offset = "0x78")]
	private byte[] codeLengthTreeCodeLength;

	[Token(Token = "0x400017C")]
	[FieldOffset(Offset = "0x80")]
	private HuffmanTree codeLengthTree;

	[Token(Token = "0x400017D")]
	[FieldOffset(Offset = "0x88")]
	private IFileFormatReader formatReader;

	[Token(Token = "0x17000075")]
	public int AvailableOutput
	{
		[Token(Token = "0x60002E1")]
		[Address(RVA = "0x19C0888", Offset = "0x19C0888", VA = "0x19C0888")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60002DC")]
	[Address(RVA = "0x19B9F9C", Offset = "0x19B9F9C", VA = "0x19B9F9C")]
	public Inflater()
	{
	}

	[Token(Token = "0x60002DD")]
	[Address(RVA = "0x19BA148", Offset = "0x19BA148", VA = "0x19BA148")]
	internal void SetFileFormatReader(IFileFormatReader reader)
	{
	}

	[Token(Token = "0x60002DE")]
	[Address(RVA = "0x19C0860", Offset = "0x19C0860", VA = "0x19C0860")]
	private void Reset()
	{
	}

	[Token(Token = "0x60002DF")]
	[Address(RVA = "0x19BA984", Offset = "0x19BA984", VA = "0x19BA984")]
	public void SetInput(byte[] inputBytes, int offset, int length)
	{
	}

	[Token(Token = "0x60002E0")]
	[Address(RVA = "0x19BA970", Offset = "0x19BA970", VA = "0x19BA970")]
	public bool Finished()
	{
		return default;
	}

	[Token(Token = "0x60002E2")]
	[Address(RVA = "0x19C08B8", Offset = "0x19C08B8", VA = "0x19C08B8")]
	public bool NeedsInput()
	{
		return default;
	}

	[Token(Token = "0x60002E3")]
	[Address(RVA = "0x19BA78C", Offset = "0x19BA78C", VA = "0x19BA78C")]
	public int Inflate(byte[] bytes, int offset, int length)
	{
		return default;
	}

	[Token(Token = "0x60002E4")]
	[Address(RVA = "0x19C09BC", Offset = "0x19C09BC", VA = "0x19C09BC")]
	private bool Decode()
	{
		return default;
	}

	[Token(Token = "0x60002E5")]
	[Address(RVA = "0x19C1B74", Offset = "0x19C1B74", VA = "0x19C1B74")]
	private bool DecodeUncompressedBlock(out bool end_of_block)
	{
		return default;
	}

	[Token(Token = "0x60002E6")]
	[Address(RVA = "0x19C16A8", Offset = "0x19C16A8", VA = "0x19C16A8")]
	private bool DecodeBlock(out bool end_of_block_code_seen)
	{
		return default;
	}

	[Token(Token = "0x60002E7")]
	[Address(RVA = "0x19C0E8C", Offset = "0x19C0E8C", VA = "0x19C0E8C")]
	private bool DecodeDynamicBlockHeader()
	{
		return default;
	}
}
