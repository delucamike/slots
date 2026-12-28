using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x2000064")]
internal class FastEncoder
{
	[Token(Token = "0x4000103")]
	[FieldOffset(Offset = "0x10")]
	private FastEncoderWindow inputWindow;

	[Token(Token = "0x4000104")]
	[FieldOffset(Offset = "0x18")]
	private Match currentMatch;

	[Token(Token = "0x4000105")]
	[FieldOffset(Offset = "0x20")]
	private double lastCompressionRatio;

	[Token(Token = "0x17000067")]
	internal int BytesInHistory
	{
		[Token(Token = "0x6000286")]
		[Address(RVA = "0x19B9688", Offset = "0x19B9688", VA = "0x19B9688")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000068")]
	internal DeflateInput UnprocessedInput
	{
		[Token(Token = "0x6000287")]
		[Address(RVA = "0x19B9B60", Offset = "0x19B9B60", VA = "0x19B9B60")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000069")]
	internal double LastCompressionRatio
	{
		[Token(Token = "0x6000289")]
		[Address(RVA = "0x19B9B04", Offset = "0x19B9B04", VA = "0x19B9B04")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000285")]
	[Address(RVA = "0x19B94EC", Offset = "0x19B94EC", VA = "0x19B94EC")]
	public FastEncoder()
	{
	}

	[Token(Token = "0x6000288")]
	[Address(RVA = "0x19B9B8C", Offset = "0x19B9B8C", VA = "0x19B9B8C")]
	internal void FlushInput()
	{
	}

	[Token(Token = "0x600028A")]
	[Address(RVA = "0x19B9BB4", Offset = "0x19B9BB4", VA = "0x19B9BB4")]
	internal void GetBlock(DeflateInput input, OutputBuffer output, int maxBytesToCopy)
	{
	}

	[Token(Token = "0x600028B")]
	[Address(RVA = "0x19B9AFC", Offset = "0x19B9AFC", VA = "0x19B9AFC")]
	internal void GetCompressedData(DeflateInput input, OutputBuffer output)
	{
	}

	[Token(Token = "0x600028C")]
	[Address(RVA = "0x19B9AF8", Offset = "0x19B9AF8", VA = "0x19B9AF8")]
	internal void GetBlockHeader(OutputBuffer output)
	{
	}

	[Token(Token = "0x600028D")]
	[Address(RVA = "0x19B9B88", Offset = "0x19B9B88", VA = "0x19B9B88")]
	internal void GetBlockFooter(OutputBuffer output)
	{
	}

	[Token(Token = "0x600028E")]
	[Address(RVA = "0x19BCE1C", Offset = "0x19BCE1C", VA = "0x19BCE1C")]
	private void GetCompressedOutput(DeflateInput input, OutputBuffer output, int maxBytesToCopy)
	{
	}

	[Token(Token = "0x600028F")]
	[Address(RVA = "0x19BD130", Offset = "0x19BD130", VA = "0x19BD130")]
	private void GetCompressedOutput(OutputBuffer output)
	{
	}

	[Token(Token = "0x6000290")]
	[Address(RVA = "0x19BD294", Offset = "0x19BD294", VA = "0x19BD294")]
	private bool InputAvailable(DeflateInput input)
	{
		return default;
	}

	[Token(Token = "0x6000291")]
	[Address(RVA = "0x19BD250", Offset = "0x19BD250", VA = "0x19BD250")]
	private bool SafeToWriteTo(OutputBuffer output)
	{
		return default;
	}

	[Token(Token = "0x6000292")]
	[Address(RVA = "0x19BD028", Offset = "0x19BD028", VA = "0x19BD028")]
	private void WriteEndOfBlock(OutputBuffer output)
	{
	}

	[Token(Token = "0x6000293")]
	[Address(RVA = "0x19BD6DC", Offset = "0x19BD6DC", VA = "0x19BD6DC")]
	internal static void WriteMatch(int matchLen, int matchPos, OutputBuffer output)
	{
	}

	[Token(Token = "0x6000294")]
	[Address(RVA = "0x19BD614", Offset = "0x19BD614", VA = "0x19BD614")]
	internal static void WriteChar(byte b, OutputBuffer output)
	{
	}

	[Token(Token = "0x6000295")]
	[Address(RVA = "0x19BCD64", Offset = "0x19BCD64", VA = "0x19BCD64")]
	internal static void WriteDeflatePreamble(OutputBuffer output)
	{
	}
}
