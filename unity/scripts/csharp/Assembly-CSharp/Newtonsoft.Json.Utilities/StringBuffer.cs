using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000965")]
internal class StringBuffer
{
	[Token(Token = "0x4002EA0")]
	[FieldOffset(Offset = "0x10")]
	private char[] _buffer;

	[Token(Token = "0x4002EA1")]
	[FieldOffset(Offset = "0x18")]
	private int _position;

	[Token(Token = "0x4002EA2")]
	[FieldOffset(Offset = "0x0")]
	private static readonly char[] _emptyBuffer;

	[Token(Token = "0x170007AC")]
	public int Position
	{
		[Token(Token = "0x6003D15")]
		[Address(RVA = "0xBC5E0C", Offset = "0xBC5E0C", VA = "0xBC5E0C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003D16")]
		[Address(RVA = "0xBC5E14", Offset = "0xBC5E14", VA = "0xBC5E14")]
		set
		{
		}
	}

	[Token(Token = "0x6003D13")]
	[Address(RVA = "0xBC5D14", Offset = "0xBC5D14", VA = "0xBC5D14")]
	public StringBuffer()
	{
	}

	[Token(Token = "0x6003D14")]
	[Address(RVA = "0xBC5D90", Offset = "0xBC5D90", VA = "0xBC5D90")]
	public StringBuffer(int initalSize)
	{
	}

	[Token(Token = "0x6003D17")]
	[Address(RVA = "0xBC5E1C", Offset = "0xBC5E1C", VA = "0xBC5E1C")]
	public void Append(char value)
	{
	}

	[Token(Token = "0x6003D18")]
	[Address(RVA = "0xBC5F3C", Offset = "0xBC5F3C", VA = "0xBC5F3C")]
	public void Clear()
	{
	}

	[Token(Token = "0x6003D19")]
	[Address(RVA = "0xBC5EA4", Offset = "0xBC5EA4", VA = "0xBC5EA4")]
	private void EnsureSize(int appendLength)
	{
	}

	[Token(Token = "0x6003D1A")]
	[Address(RVA = "0xBC5FB0", Offset = "0xBC5FB0", VA = "0xBC5FB0", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6003D1B")]
	[Address(RVA = "0xBC5FCC", Offset = "0xBC5FCC", VA = "0xBC5FCC")]
	public string ToString(int start, int length)
	{
		return null;
	}

	[Token(Token = "0x6003D1C")]
	[Address(RVA = "0xBC5FF0", Offset = "0xBC5FF0", VA = "0xBC5FF0")]
	public char[] GetInternalBuffer()
	{
		return null;
	}
}
