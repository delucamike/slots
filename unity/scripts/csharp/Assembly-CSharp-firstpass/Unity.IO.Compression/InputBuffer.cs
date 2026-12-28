using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x2000073")]
internal class InputBuffer
{
	[Token(Token = "0x4000196")]
	[FieldOffset(Offset = "0x10")]
	private byte[] buffer;

	[Token(Token = "0x4000197")]
	[FieldOffset(Offset = "0x18")]
	private int start;

	[Token(Token = "0x4000198")]
	[FieldOffset(Offset = "0x1C")]
	private int end;

	[Token(Token = "0x4000199")]
	[FieldOffset(Offset = "0x20")]
	private uint bitBuffer;

	[Token(Token = "0x400019A")]
	[FieldOffset(Offset = "0x24")]
	private int bitsInBuffer;

	[Token(Token = "0x17000076")]
	public int AvailableBits
	{
		[Token(Token = "0x60002EA")]
		[Address(RVA = "0x19C07CC", Offset = "0x19C07CC", VA = "0x19C07CC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000077")]
	public int AvailableBytes
	{
		[Token(Token = "0x60002EB")]
		[Address(RVA = "0x19C238C", Offset = "0x19C238C", VA = "0x19C238C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60002E9")]
	[Address(RVA = "0x19C0858", Offset = "0x19C0858", VA = "0x19C0858")]
	public InputBuffer()
	{
	}

	[Token(Token = "0x60002EC")]
	[Address(RVA = "0x19C0D74", Offset = "0x19C0D74", VA = "0x19C0D74")]
	public bool EnsureBitsAvailable(int count)
	{
		return default;
	}

	[Token(Token = "0x60002ED")]
	[Address(RVA = "0x19C065C", Offset = "0x19C065C", VA = "0x19C065C")]
	public uint TryLoad16Bits()
	{
		return default;
	}

	[Token(Token = "0x60002EE")]
	[Address(RVA = "0x19C23AC", Offset = "0x19C23AC", VA = "0x19C23AC")]
	private uint GetBitMask(int count)
	{
		return default;
	}

	[Token(Token = "0x60002EF")]
	[Address(RVA = "0x19BEA44", Offset = "0x19BEA44", VA = "0x19BEA44")]
	public int GetBits(int count)
	{
		return default;
	}

	[Token(Token = "0x60002F0")]
	[Address(RVA = "0x19C23C0", Offset = "0x19C23C0", VA = "0x19C23C0")]
	public int CopyTo(byte[] output, int offset, int length)
	{
		return default;
	}

	[Token(Token = "0x60002F1")]
	[Address(RVA = "0x19C08E8", Offset = "0x19C08E8", VA = "0x19C08E8")]
	public bool NeedsInput()
	{
		return default;
	}

	[Token(Token = "0x60002F2")]
	[Address(RVA = "0x19C0878", Offset = "0x19C0878", VA = "0x19C0878")]
	public void SetInput(byte[] buffer, int offset, int length)
	{
	}

	[Token(Token = "0x60002F3")]
	[Address(RVA = "0x19C07D4", Offset = "0x19C07D4", VA = "0x19C07D4")]
	public void SkipBits(int n)
	{
	}

	[Token(Token = "0x60002F4")]
	[Address(RVA = "0x19BEBCC", Offset = "0x19BEBCC", VA = "0x19BEBCC")]
	public void SkipToByteBoundary()
	{
	}
}
