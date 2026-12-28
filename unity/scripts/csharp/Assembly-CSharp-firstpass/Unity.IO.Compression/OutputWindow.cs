using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x2000079")]
internal class OutputWindow
{
	[Token(Token = "0x40001AA")]
	private const int WindowSize = 32768;

	[Token(Token = "0x40001AB")]
	private const int WindowMask = 32767;

	[Token(Token = "0x40001AC")]
	[FieldOffset(Offset = "0x10")]
	private byte[] window;

	[Token(Token = "0x40001AD")]
	[FieldOffset(Offset = "0x18")]
	private int end;

	[Token(Token = "0x40001AE")]
	[FieldOffset(Offset = "0x1C")]
	private int bytesUsed;

	[Token(Token = "0x1700007F")]
	public int FreeBytes
	{
		[Token(Token = "0x6000313")]
		[Address(RVA = "0x19C1F60", Offset = "0x19C1F60", VA = "0x19C1F60")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000080")]
	public int AvailableBytes
	{
		[Token(Token = "0x6000314")]
		[Address(RVA = "0x19C08B0", Offset = "0x19C08B0", VA = "0x19C08B0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600030F")]
	[Address(RVA = "0x19C07EC", Offset = "0x19C07EC", VA = "0x19C07EC")]
	public OutputWindow()
	{
	}

	[Token(Token = "0x6000310")]
	[Address(RVA = "0x19C1F70", Offset = "0x19C1F70", VA = "0x19C1F70")]
	public void Write(byte b)
	{
	}

	[Token(Token = "0x6000311")]
	[Address(RVA = "0x19C1FE0", Offset = "0x19C1FE0", VA = "0x19C1FE0")]
	public void WriteLengthDistance(int length, int distance)
	{
	}

	[Token(Token = "0x6000312")]
	[Address(RVA = "0x19C1E44", Offset = "0x19C1E44", VA = "0x19C1E44")]
	public int CopyFrom(InputBuffer input, int length)
	{
		return default;
	}

	[Token(Token = "0x6000315")]
	[Address(RVA = "0x19C08F8", Offset = "0x19C08F8", VA = "0x19C08F8")]
	public int CopyTo(byte[] output, int offset, int length)
	{
		return default;
	}
}
