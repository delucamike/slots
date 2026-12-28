using System;
using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x200005E")]
internal class DeflaterManaged : IDeflater, IDisposable
{
	[Token(Token = "0x200005F")]
	private enum DeflaterState
	{
		[Token(Token = "0x40000E1")]
		NotStarted,
		[Token(Token = "0x40000E2")]
		SlowDownForIncompressible1,
		[Token(Token = "0x40000E3")]
		SlowDownForIncompressible2,
		[Token(Token = "0x40000E4")]
		StartingSmallData,
		[Token(Token = "0x40000E5")]
		CompressThenCheck,
		[Token(Token = "0x40000E6")]
		CheckingForIncompressible,
		[Token(Token = "0x40000E7")]
		HandlingSmallData
	}

	[Token(Token = "0x40000D6")]
	private const int MinBlockSize = 256;

	[Token(Token = "0x40000D7")]
	private const int MaxHeaderFooterGoo = 120;

	[Token(Token = "0x40000D8")]
	private const int CleanCopySize = 8072;

	[Token(Token = "0x40000D9")]
	private const double BadCompressionThreshold = 1.0;

	[Token(Token = "0x40000DA")]
	[FieldOffset(Offset = "0x10")]
	private FastEncoder deflateEncoder;

	[Token(Token = "0x40000DB")]
	[FieldOffset(Offset = "0x18")]
	private CopyEncoder copyEncoder;

	[Token(Token = "0x40000DC")]
	[FieldOffset(Offset = "0x20")]
	private DeflateInput input;

	[Token(Token = "0x40000DD")]
	[FieldOffset(Offset = "0x28")]
	private OutputBuffer output;

	[Token(Token = "0x40000DE")]
	[FieldOffset(Offset = "0x30")]
	private DeflaterState processingState;

	[Token(Token = "0x40000DF")]
	[FieldOffset(Offset = "0x38")]
	private DeflateInput inputFromHistory;

	[Token(Token = "0x6000247")]
	[Address(RVA = "0x19B9420", Offset = "0x19B9420", VA = "0x19B9420")]
	internal DeflaterManaged()
	{
	}

	[Token(Token = "0x6000248")]
	[Address(RVA = "0x19B9588", Offset = "0x19B9588", VA = "0x19B9588")]
	private bool NeedsInput()
	{
		return default;
	}

	[Token(Token = "0x6000249")]
	[Address(RVA = "0x19B962C", Offset = "0x19B962C", VA = "0x19B962C", Slot = "4")]
	private bool Unity_002EIO_002ECompression_002EIDeflater_002ENeedsInput()
	{
		return default;
	}

	[Token(Token = "0x600024A")]
	[Address(RVA = "0x19B96B4", Offset = "0x19B96B4", VA = "0x19B96B4", Slot = "5")]
	private void Unity_002EIO_002ECompression_002EIDeflater_002ESetInput(byte[] inputBuffer, int startIndex, int count)
	{
	}

	[Token(Token = "0x600024B")]
	[Address(RVA = "0x19B9750", Offset = "0x19B9750", VA = "0x19B9750", Slot = "6")]
	private int Unity_002EIO_002ECompression_002EIDeflater_002EGetDeflateOutput(byte[] outputBuffer)
	{
		return default;
	}

	[Token(Token = "0x600024C")]
	[Address(RVA = "0x19B9C0C", Offset = "0x19B9C0C", VA = "0x19B9C0C", Slot = "7")]
	private bool Unity_002EIO_002ECompression_002EIDeflater_002EFinish(byte[] outputBuffer, out int bytesRead)
	{
		return default;
	}

	[Token(Token = "0x600024D")]
	[Address(RVA = "0x19B9CEC", Offset = "0x19B9CEC", VA = "0x19B9CEC", Slot = "8")]
	private void System_002EIDisposable_002EDispose()
	{
	}

	[Token(Token = "0x600024E")]
	[Address(RVA = "0x19B9CF0", Offset = "0x19B9CF0", VA = "0x19B9CF0")]
	protected void Dispose(bool disposing)
	{
	}

	[Token(Token = "0x600024F")]
	[Address(RVA = "0x19B9B0C", Offset = "0x19B9B0C", VA = "0x19B9B0C")]
	private bool UseCompressed(double ratio)
	{
		return default;
	}

	[Token(Token = "0x6000250")]
	[Address(RVA = "0x19B9B2C", Offset = "0x19B9B2C", VA = "0x19B9B2C")]
	private void FlushInputWindows()
	{
	}

	[Token(Token = "0x6000251")]
	[Address(RVA = "0x19B9CB4", Offset = "0x19B9CB4", VA = "0x19B9CB4")]
	private void WriteFinal()
	{
	}
}
