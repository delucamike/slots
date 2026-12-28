using System;
using Il2CppDummyDll;

[Token(Token = "0x20009E5")]
public class AkTriangleArray : IDisposable
{
	[Token(Token = "0x400325D")]
	[FieldOffset(Offset = "0x10")]
	private readonly int SIZE_OF_AKTRIANGLE;

	[Token(Token = "0x400325E")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Buffer;

	[Token(Token = "0x400325F")]
	[FieldOffset(Offset = "0x20")]
	private int m_Count;

	[Token(Token = "0x60046D4")]
	[Address(RVA = "0x18C53C4", Offset = "0x18C53C4", VA = "0x18C53C4")]
	public AkTriangleArray(int count)
	{
	}

	[Token(Token = "0x60046D5")]
	[Address(RVA = "0x18C7404", Offset = "0x18C7404", VA = "0x18C7404", Slot = "4")]
	public void Dispose()
	{
	}

	[Token(Token = "0x60046D6")]
	[Address(RVA = "0x18C7528", Offset = "0x18C7528", VA = "0x18C7528", Slot = "1")]
	~AkTriangleArray()
	{
	}

	[Token(Token = "0x60046D7")]
	[Address(RVA = "0x18C7598", Offset = "0x18C7598", VA = "0x18C7598")]
	public void Reset()
	{
	}

	[Token(Token = "0x60046D8")]
	[Address(RVA = "0x18C551C", Offset = "0x18C551C", VA = "0x18C551C")]
	public AkTriangle GetTriangle(int index)
	{
		return null;
	}

	[Token(Token = "0x60046D9")]
	[Address(RVA = "0x18C75A0", Offset = "0x18C75A0", VA = "0x18C75A0")]
	public IntPtr GetBuffer()
	{
		return default;
	}

	[Token(Token = "0x60046DA")]
	[Address(RVA = "0x18C75A8", Offset = "0x18C75A8", VA = "0x18C75A8")]
	public int Count()
	{
		return default;
	}

	[Token(Token = "0x60046DB")]
	[Address(RVA = "0x18C73C0", Offset = "0x18C73C0", VA = "0x18C73C0")]
	private IntPtr GetObjectPtr(int index)
	{
		return default;
	}
}
