using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x2000075")]
internal class Match
{
	[Token(Token = "0x400019B")]
	[FieldOffset(Offset = "0x10")]
	private MatchState state;

	[Token(Token = "0x400019C")]
	[FieldOffset(Offset = "0x14")]
	private int pos;

	[Token(Token = "0x400019D")]
	[FieldOffset(Offset = "0x18")]
	private int len;

	[Token(Token = "0x400019E")]
	[FieldOffset(Offset = "0x1C")]
	private byte symbol;

	[Token(Token = "0x17000078")]
	internal MatchState State
	{
		[Token(Token = "0x60002FA")]
		[Address(RVA = "0x19BD604", Offset = "0x19BD604", VA = "0x19BD604")]
		get
		{
			return default;
		}
		[Token(Token = "0x60002FB")]
		[Address(RVA = "0x19BE3A4", Offset = "0x19BE3A4", VA = "0x19BE3A4")]
		set
		{
		}
	}

	[Token(Token = "0x17000079")]
	internal int Position
	{
		[Token(Token = "0x60002FC")]
		[Address(RVA = "0x19BD6D4", Offset = "0x19BD6D4", VA = "0x19BD6D4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60002FD")]
		[Address(RVA = "0x19BE3B4", Offset = "0x19BE3B4", VA = "0x19BE3B4")]
		set
		{
		}
	}

	[Token(Token = "0x1700007A")]
	internal int Length
	{
		[Token(Token = "0x60002FE")]
		[Address(RVA = "0x19BD6CC", Offset = "0x19BD6CC", VA = "0x19BD6CC")]
		get
		{
			return default;
		}
		[Token(Token = "0x60002FF")]
		[Address(RVA = "0x19BE3BC", Offset = "0x19BE3BC", VA = "0x19BE3BC")]
		set
		{
		}
	}

	[Token(Token = "0x1700007B")]
	internal byte Symbol
	{
		[Token(Token = "0x6000300")]
		[Address(RVA = "0x19BD60C", Offset = "0x19BD60C", VA = "0x19BD60C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000301")]
		[Address(RVA = "0x19BE3AC", Offset = "0x19BE3AC", VA = "0x19BE3AC")]
		set
		{
		}
	}

	[Token(Token = "0x60002F9")]
	[Address(RVA = "0x19BCCA0", Offset = "0x19BCCA0", VA = "0x19BCCA0")]
	public Match()
	{
	}
}
