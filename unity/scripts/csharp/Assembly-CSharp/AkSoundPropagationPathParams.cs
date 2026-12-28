using System;
using Il2CppDummyDll;

[Token(Token = "0x20009C1")]
public class AkSoundPropagationPathParams : IDisposable
{
	[Token(Token = "0x4003204")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003205")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x1700089D")]
	public AkVector listenerPos
	{
		[Token(Token = "0x60045D7")]
		[Address(RVA = "0x18C2730", Offset = "0x18C2730", VA = "0x18C2730")]
		get
		{
			return null;
		}
		[Token(Token = "0x60045D6")]
		[Address(RVA = "0x18C267C", Offset = "0x18C267C", VA = "0x18C267C")]
		set
		{
		}
	}

	[Token(Token = "0x1700089E")]
	public AkVector emitterPos
	{
		[Token(Token = "0x60045D9")]
		[Address(RVA = "0x18C28A4", Offset = "0x18C28A4", VA = "0x18C28A4")]
		get
		{
			return null;
		}
		[Token(Token = "0x60045D8")]
		[Address(RVA = "0x18C27F0", Offset = "0x18C27F0", VA = "0x18C27F0")]
		set
		{
		}
	}

	[Token(Token = "0x1700089F")]
	public uint numValidPaths
	{
		[Token(Token = "0x60045DB")]
		[Address(RVA = "0x18C29E4", Offset = "0x18C29E4", VA = "0x18C29E4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60045DA")]
		[Address(RVA = "0x18C2964", Offset = "0x18C2964", VA = "0x18C2964")]
		set
		{
		}
	}

	[Token(Token = "0x60045D0")]
	[Address(RVA = "0x18C23B8", Offset = "0x18C23B8", VA = "0x18C23B8")]
	internal AkSoundPropagationPathParams(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60045D1")]
	[Address(RVA = "0x18C23F8", Offset = "0x18C23F8", VA = "0x18C23F8")]
	public AkSoundPropagationPathParams()
	{
	}

	[Token(Token = "0x60045D2")]
	[Address(RVA = "0x18C2480", Offset = "0x18C2480", VA = "0x18C2480")]
	internal static IntPtr getCPtr(AkSoundPropagationPathParams obj)
	{
		return default;
	}

	[Token(Token = "0x60045D3")]
	[Address(RVA = "0x18C24D0", Offset = "0x18C24D0", VA = "0x18C24D0", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60045D4")]
	[Address(RVA = "0x18C2504", Offset = "0x18C2504", VA = "0x18C2504", Slot = "1")]
	~AkSoundPropagationPathParams()
	{
	}

	[Token(Token = "0x60045D5")]
	[Address(RVA = "0x18C2570", Offset = "0x18C2570", VA = "0x18C2570", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
