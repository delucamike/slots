using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x2000077")]
internal class OutputBuffer
{
	[Token(Token = "0x2000078")]
	internal struct BufferState
	{
		[Token(Token = "0x40001A7")]
		[FieldOffset(Offset = "0x0")]
		internal int pos;

		[Token(Token = "0x40001A8")]
		[FieldOffset(Offset = "0x4")]
		internal uint bitBuf;

		[Token(Token = "0x40001A9")]
		[FieldOffset(Offset = "0x8")]
		internal int bitCount;
	}

	[Token(Token = "0x40001A3")]
	[FieldOffset(Offset = "0x10")]
	private byte[] byteBuffer;

	[Token(Token = "0x40001A4")]
	[FieldOffset(Offset = "0x18")]
	private int pos;

	[Token(Token = "0x40001A5")]
	[FieldOffset(Offset = "0x1C")]
	private uint bitBuf;

	[Token(Token = "0x40001A6")]
	[FieldOffset(Offset = "0x20")]
	private int bitCount;

	[Token(Token = "0x1700007C")]
	internal int BytesWritten
	{
		[Token(Token = "0x6000304")]
		[Address(RVA = "0x19B9C04", Offset = "0x19B9C04", VA = "0x19B9C04")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700007D")]
	internal int FreeBytes
	{
		[Token(Token = "0x6000305")]
		[Address(RVA = "0x19B8EFC", Offset = "0x19B8EFC", VA = "0x19B8EFC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700007E")]
	internal int BitsInBuffer
	{
		[Token(Token = "0x600030C")]
		[Address(RVA = "0x19B8F30", Offset = "0x19B8F30", VA = "0x19B8F30")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000302")]
	[Address(RVA = "0x19B9580", Offset = "0x19B9580", VA = "0x19B9580")]
	public OutputBuffer()
	{
	}

	[Token(Token = "0x6000303")]
	[Address(RVA = "0x19B9ADC", Offset = "0x19B9ADC", VA = "0x19B9ADC")]
	internal void UpdateBuffer(byte[] output)
	{
	}

	[Token(Token = "0x6000306")]
	[Address(RVA = "0x19B91B4", Offset = "0x19B91B4", VA = "0x19B91B4")]
	internal void WriteUInt16(ushort value)
	{
	}

	[Token(Token = "0x6000307")]
	[Address(RVA = "0x19B8F4C", Offset = "0x19B8F4C", VA = "0x19B8F4C")]
	internal void WriteBits(int n, uint bits)
	{
	}

	[Token(Token = "0x6000308")]
	[Address(RVA = "0x19B9018", Offset = "0x19B9018", VA = "0x19B9018")]
	internal void FlushBits()
	{
	}

	[Token(Token = "0x6000309")]
	[Address(RVA = "0x19B9140", Offset = "0x19B9140", VA = "0x19B9140")]
	internal void WriteBytes(byte[] byteArray, int offset, int count)
	{
	}

	[Token(Token = "0x600030A")]
	[Address(RVA = "0x19C24E8", Offset = "0x19C24E8", VA = "0x19C24E8")]
	private void WriteBytesUnaligned(byte[] byteArray, int offset, int count)
	{
	}

	[Token(Token = "0x600030B")]
	[Address(RVA = "0x19C256C", Offset = "0x19C256C", VA = "0x19C256C")]
	private void WriteByteUnaligned(byte b)
	{
	}

	[Token(Token = "0x600030D")]
	[Address(RVA = "0x19B9AE8", Offset = "0x19B9AE8", VA = "0x19B9AE8")]
	internal BufferState DumpState()
	{
		return default;
	}

	[Token(Token = "0x600030E")]
	[Address(RVA = "0x19B9B1C", Offset = "0x19B9B1C", VA = "0x19B9B1C")]
	internal void RestoreState(BufferState state)
	{
	}
}
