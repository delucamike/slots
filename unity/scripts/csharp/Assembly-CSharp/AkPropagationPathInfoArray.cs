using System;
using Il2CppDummyDll;

[Token(Token = "0x20009E2")]
public class AkPropagationPathInfoArray : IDisposable
{
	[Token(Token = "0x4003257")]
	[FieldOffset(Offset = "0x10")]
	private readonly int SIZE_OF_STRUCTURE;

	[Token(Token = "0x4003258")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Buffer;

	[Token(Token = "0x4003259")]
	[FieldOffset(Offset = "0x20")]
	private int m_Count;

	[Token(Token = "0x60046C0")]
	[Address(RVA = "0xB430D8", Offset = "0xB430D8", VA = "0xB430D8")]
	public AkPropagationPathInfoArray(int count)
	{
	}

	[Token(Token = "0x60046C1")]
	[Address(RVA = "0xB4321C", Offset = "0xB4321C", VA = "0xB4321C", Slot = "4")]
	public void Dispose()
	{
	}

	[Token(Token = "0x60046C2")]
	[Address(RVA = "0xB432B0", Offset = "0xB432B0", VA = "0xB432B0", Slot = "1")]
	~AkPropagationPathInfoArray()
	{
	}

	[Token(Token = "0x60046C3")]
	[Address(RVA = "0xB43320", Offset = "0xB43320", VA = "0xB43320")]
	public void Reset()
	{
	}

	[Token(Token = "0x60046C4")]
	[Address(RVA = "0xB43328", Offset = "0xB43328", VA = "0xB43328")]
	public AkPropagationPathInfoProxy GetPropagationPathInfo(int index)
	{
		return null;
	}

	[Token(Token = "0x60046C5")]
	[Address(RVA = "0xB434B4", Offset = "0xB434B4", VA = "0xB434B4")]
	public IntPtr GetBuffer()
	{
		return default;
	}

	[Token(Token = "0x60046C6")]
	[Address(RVA = "0xB434BC", Offset = "0xB434BC", VA = "0xB434BC")]
	public int Count()
	{
		return default;
	}

	[Token(Token = "0x60046C7")]
	[Address(RVA = "0xB433D8", Offset = "0xB433D8", VA = "0xB433D8")]
	private IntPtr GetObjectPtr(int index)
	{
		return default;
	}
}
