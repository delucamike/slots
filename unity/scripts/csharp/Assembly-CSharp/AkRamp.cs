using System;
using Il2CppDummyDll;

[Token(Token = "0x20009BA")]
public class AkRamp : IDisposable
{
	[Token(Token = "0x40031A2")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x40031A3")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x17000883")]
	public float fPrev
	{
		[Token(Token = "0x600457E")]
		[Address(RVA = "0xB44138", Offset = "0xB44138", VA = "0xB44138")]
		get
		{
			return default;
		}
		[Token(Token = "0x600457D")]
		[Address(RVA = "0xB44018", Offset = "0xB44018", VA = "0xB44018")]
		set
		{
		}
	}

	[Token(Token = "0x17000884")]
	public float fNext
	{
		[Token(Token = "0x6004580")]
		[Address(RVA = "0xB44358", Offset = "0xB44358", VA = "0xB44358")]
		get
		{
			return default;
		}
		[Token(Token = "0x600457F")]
		[Address(RVA = "0xB44238", Offset = "0xB44238", VA = "0xB44238")]
		set
		{
		}
	}

	[Token(Token = "0x6004576")]
	[Address(RVA = "0xB43B08", Offset = "0xB43B08", VA = "0xB43B08")]
	internal AkRamp(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6004577")]
	[Address(RVA = "0xB43B48", Offset = "0xB43B48", VA = "0xB43B48")]
	public AkRamp()
	{
	}

	[Token(Token = "0x6004578")]
	[Address(RVA = "0xB43C50", Offset = "0xB43C50", VA = "0xB43C50")]
	public AkRamp(float in_fPrev, float in_fNext)
	{
	}

	[Token(Token = "0x6004579")]
	[Address(RVA = "0xB43D8C", Offset = "0xB43D8C", VA = "0xB43D8C")]
	internal static IntPtr getCPtr(AkRamp obj)
	{
		return default;
	}

	[Token(Token = "0x600457A")]
	[Address(RVA = "0xB43DDC", Offset = "0xB43DDC", VA = "0xB43DDC", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x600457B")]
	[Address(RVA = "0xB43E10", Offset = "0xB43E10", VA = "0xB43E10", Slot = "1")]
	~AkRamp()
	{
	}

	[Token(Token = "0x600457C")]
	[Address(RVA = "0xB43E7C", Offset = "0xB43E7C", VA = "0xB43E7C", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
