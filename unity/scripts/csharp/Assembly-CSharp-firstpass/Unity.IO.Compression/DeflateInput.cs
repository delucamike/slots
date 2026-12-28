using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x200005C")]
internal class DeflateInput
{
	[Token(Token = "0x200005D")]
	internal struct InputState
	{
		[Token(Token = "0x40000D4")]
		[FieldOffset(Offset = "0x0")]
		internal int count;

		[Token(Token = "0x40000D5")]
		[FieldOffset(Offset = "0x4")]
		internal int startIndex;
	}

	[Token(Token = "0x40000D1")]
	[FieldOffset(Offset = "0x10")]
	private byte[] buffer;

	[Token(Token = "0x40000D2")]
	[FieldOffset(Offset = "0x18")]
	private int count;

	[Token(Token = "0x40000D3")]
	[FieldOffset(Offset = "0x1C")]
	private int startIndex;

	[Token(Token = "0x17000059")]
	internal byte[] Buffer
	{
		[Token(Token = "0x600023E")]
		[Address(RVA = "0x19B9130", Offset = "0x19B9130", VA = "0x19B9130")]
		get
		{
			return null;
		}
		[Token(Token = "0x600023F")]
		[Address(RVA = "0x19B93F4", Offset = "0x19B93F4", VA = "0x19B93F4")]
		set
		{
		}
	}

	[Token(Token = "0x1700005A")]
	internal int Count
	{
		[Token(Token = "0x6000240")]
		[Address(RVA = "0x19B8EF4", Offset = "0x19B8EF4", VA = "0x19B8EF4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000241")]
		[Address(RVA = "0x19B93FC", Offset = "0x19B93FC", VA = "0x19B93FC")]
		set
		{
		}
	}

	[Token(Token = "0x1700005B")]
	internal int StartIndex
	{
		[Token(Token = "0x6000242")]
		[Address(RVA = "0x19B9138", Offset = "0x19B9138", VA = "0x19B9138")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000243")]
		[Address(RVA = "0x19B9404", Offset = "0x19B9404", VA = "0x19B9404")]
		set
		{
		}
	}

	[Token(Token = "0x600023D")]
	[Address(RVA = "0x19B93EC", Offset = "0x19B93EC", VA = "0x19B93EC")]
	public DeflateInput()
	{
	}

	[Token(Token = "0x6000244")]
	[Address(RVA = "0x19B91A0", Offset = "0x19B91A0", VA = "0x19B91A0")]
	internal void ConsumeBytes(int n)
	{
	}

	[Token(Token = "0x6000245")]
	[Address(RVA = "0x19B940C", Offset = "0x19B940C", VA = "0x19B940C")]
	internal InputState DumpState()
	{
		return default;
	}

	[Token(Token = "0x6000246")]
	[Address(RVA = "0x19B9414", Offset = "0x19B9414", VA = "0x19B9414")]
	internal void RestoreState(InputState state)
	{
	}
}
