using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20009E1")]
public class AkPositionArray : IDisposable
{
	[Token(Token = "0x4003253")]
	[FieldOffset(Offset = "0x10")]
	public IntPtr m_Buffer;

	[Token(Token = "0x4003254")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Current;

	[Token(Token = "0x4003255")]
	[FieldOffset(Offset = "0x20")]
	private uint m_MaxCount;

	[Token(Token = "0x170008B9")]
	[field: Token(Token = "0x4003256")]
	[field: FieldOffset(Offset = "0x24")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A950", Offset = "0x85A950")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85A950", Offset = "0x85A950")]
	public uint Count
	{
		[Token(Token = "0x60046BA")]
		[Address(RVA = "0xB3F020", Offset = "0xB3F020", VA = "0xB3F020")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A98C", Offset = "0x85A98C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60046BB")]
		[Address(RVA = "0xB3F018", Offset = "0xB3F018", VA = "0xB3F018")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A99C", Offset = "0x85A99C")]
		private set
		{
		}
	}

	[Token(Token = "0x60046B9")]
	[Address(RVA = "0xB3EF84", Offset = "0xB3EF84", VA = "0xB3EF84")]
	public AkPositionArray(uint in_Count)
	{
	}

	[Token(Token = "0x60046BC")]
	[Address(RVA = "0xB3F028", Offset = "0xB3F028", VA = "0xB3F028", Slot = "4")]
	public void Dispose()
	{
	}

	[Token(Token = "0x60046BD")]
	[Address(RVA = "0xB3F0BC", Offset = "0xB3F0BC", VA = "0xB3F0BC", Slot = "1")]
	~AkPositionArray()
	{
	}

	[Token(Token = "0x60046BE")]
	[Address(RVA = "0xB3F12C", Offset = "0xB3F12C", VA = "0xB3F12C")]
	public void Reset()
	{
	}

	[Token(Token = "0x60046BF")]
	[Address(RVA = "0xB3F13C", Offset = "0xB3F13C", VA = "0xB3F13C")]
	public void Add(Vector3 in_Pos, Vector3 in_Forward, Vector3 in_Top)
	{
	}
}
