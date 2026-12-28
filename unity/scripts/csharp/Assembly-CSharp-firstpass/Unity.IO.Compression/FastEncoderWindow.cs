using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x2000066")]
internal class FastEncoderWindow
{
	[Token(Token = "0x4000118")]
	[FieldOffset(Offset = "0x10")]
	private byte[] window;

	[Token(Token = "0x4000119")]
	[FieldOffset(Offset = "0x18")]
	private int bufPos;

	[Token(Token = "0x400011A")]
	[FieldOffset(Offset = "0x1C")]
	private int bufEnd;

	[Token(Token = "0x400011B")]
	private const int FastEncoderHashShift = 4;

	[Token(Token = "0x400011C")]
	private const int FastEncoderHashtableSize = 2048;

	[Token(Token = "0x400011D")]
	private const int FastEncoderHashMask = 2047;

	[Token(Token = "0x400011E")]
	private const int FastEncoderWindowSize = 8192;

	[Token(Token = "0x400011F")]
	private const int FastEncoderWindowMask = 8191;

	[Token(Token = "0x4000120")]
	private const int FastEncoderMatch3DistThreshold = 16384;

	[Token(Token = "0x4000121")]
	internal const int MaxMatch = 258;

	[Token(Token = "0x4000122")]
	internal const int MinMatch = 3;

	[Token(Token = "0x4000123")]
	private const int SearchDepth = 32;

	[Token(Token = "0x4000124")]
	private const int GoodLength = 4;

	[Token(Token = "0x4000125")]
	private const int NiceLength = 32;

	[Token(Token = "0x4000126")]
	private const int LazyMatchThreshold = 6;

	[Token(Token = "0x4000127")]
	[FieldOffset(Offset = "0x20")]
	private ushort[] prev;

	[Token(Token = "0x4000128")]
	[FieldOffset(Offset = "0x28")]
	private ushort[] lookup;

	[Token(Token = "0x1700006A")]
	public int BytesAvailable
	{
		[Token(Token = "0x600029A")]
		[Address(RVA = "0x19BCCA8", Offset = "0x19BCCA8", VA = "0x19BCCA8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700006B")]
	public DeflateInput UnprocessedInput
	{
		[Token(Token = "0x600029B")]
		[Address(RVA = "0x19BCCB4", Offset = "0x19BCCB4", VA = "0x19BCCB4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700006C")]
	public int FreeWindowSpace
	{
		[Token(Token = "0x600029E")]
		[Address(RVA = "0x19BD0D8", Offset = "0x19BD0D8", VA = "0x19BD0D8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000299")]
	[Address(RVA = "0x19BCC78", Offset = "0x19BCC78", VA = "0x19BCC78")]
	public FastEncoderWindow()
	{
	}

	[Token(Token = "0x600029C")]
	[Address(RVA = "0x19BCD60", Offset = "0x19BCD60", VA = "0x19BCD60")]
	public void FlushWindow()
	{
	}

	[Token(Token = "0x600029D")]
	[Address(RVA = "0x19BDD70", Offset = "0x19BDD70", VA = "0x19BDD70")]
	private void ResetWindow()
	{
	}

	[Token(Token = "0x600029F")]
	[Address(RVA = "0x19BD0E8", Offset = "0x19BD0E8", VA = "0x19BD0E8")]
	public void CopyBytes(byte[] inputBuffer, int startIndex, int count)
	{
	}

	[Token(Token = "0x60002A0")]
	[Address(RVA = "0x19BDE24", Offset = "0x19BDE24", VA = "0x19BDE24")]
	public void MoveWindows()
	{
	}

	[Token(Token = "0x60002A1")]
	[Address(RVA = "0x19BDFA4", Offset = "0x19BDFA4", VA = "0x19BDFA4")]
	private uint HashValue(uint hash, byte b)
	{
		return default;
	}

	[Token(Token = "0x60002A2")]
	[Address(RVA = "0x19BDFB0", Offset = "0x19BDFB0", VA = "0x19BDFB0")]
	private uint InsertString(ref uint hash)
	{
		return default;
	}

	[Token(Token = "0x60002A3")]
	[Address(RVA = "0x19BE0CC", Offset = "0x19BE0CC", VA = "0x19BE0CC")]
	private void InsertStrings(ref uint hash, int matchLen)
	{
	}

	[Token(Token = "0x60002A4")]
	[Address(RVA = "0x19BD2EC", Offset = "0x19BD2EC", VA = "0x19BD2EC")]
	internal bool GetNextSymbolOrMatch(Match match)
	{
		return default;
	}

	[Token(Token = "0x60002A5")]
	[Address(RVA = "0x19BE140", Offset = "0x19BE140", VA = "0x19BE140")]
	private int FindMatch(int search, out int matchPos, int searchDepth, int niceLength)
	{
		return default;
	}

	[Token(Token = "0x60002A6")]
	[Address(RVA = "0x19BE3C4", Offset = "0x19BE3C4", VA = "0x19BE3C4")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x817BC8", Offset = "0x817BC8")]
	private void VerifyHashes()
	{
	}

	[Token(Token = "0x60002A7")]
	[Address(RVA = "0x19BE47C", Offset = "0x19BE47C", VA = "0x19BE47C")]
	private uint RecalculateHash(int position)
	{
		return default;
	}
}
