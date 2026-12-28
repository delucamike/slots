using System;
using Il2CppDummyDll;

[Token(Token = "0x20009E4")]
public class AkSoundPathInfoArray : IDisposable
{
	[Token(Token = "0x400325A")]
	[FieldOffset(Offset = "0x10")]
	private readonly int SIZE_OF_STRUCTURE;

	[Token(Token = "0x400325B")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Buffer;

	[Token(Token = "0x400325C")]
	[FieldOffset(Offset = "0x20")]
	private int m_Count;

	[Token(Token = "0x60046CC")]
	[Address(RVA = "0x18C1B44", Offset = "0x18C1B44", VA = "0x18C1B44")]
	public AkSoundPathInfoArray(int count)
	{
	}

	[Token(Token = "0x60046CD")]
	[Address(RVA = "0x18C1C08", Offset = "0x18C1C08", VA = "0x18C1C08", Slot = "4")]
	public void Dispose()
	{
	}

	[Token(Token = "0x60046CE")]
	[Address(RVA = "0x18C1C9C", Offset = "0x18C1C9C", VA = "0x18C1C9C", Slot = "1")]
	~AkSoundPathInfoArray()
	{
	}

	[Token(Token = "0x60046CF")]
	[Address(RVA = "0x18C1D0C", Offset = "0x18C1D0C", VA = "0x18C1D0C")]
	public void Reset()
	{
	}

	[Token(Token = "0x60046D0")]
	[Address(RVA = "0x18C1D14", Offset = "0x18C1D14", VA = "0x18C1D14")]
	public AkSoundPathInfoProxy GetSoundPathInfo(int index)
	{
		return null;
	}

	[Token(Token = "0x60046D1")]
	[Address(RVA = "0x18C1EA8", Offset = "0x18C1EA8", VA = "0x18C1EA8")]
	public IntPtr GetBuffer()
	{
		return default;
	}

	[Token(Token = "0x60046D2")]
	[Address(RVA = "0x18C1EB0", Offset = "0x18C1EB0", VA = "0x18C1EB0")]
	public int Count()
	{
		return default;
	}

	[Token(Token = "0x60046D3")]
	[Address(RVA = "0x18C1DC4", Offset = "0x18C1DC4", VA = "0x18C1DC4")]
	private IntPtr GetObjectPtr(int index)
	{
		return default;
	}
}
