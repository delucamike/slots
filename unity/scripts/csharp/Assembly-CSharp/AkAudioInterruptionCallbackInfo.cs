using System;
using Il2CppDummyDll;

[Token(Token = "0x2000977")]
public class AkAudioInterruptionCallbackInfo : IDisposable
{
	[Token(Token = "0x4003017")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003018")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x170007CD")]
	public bool bEnterInterruption
	{
		[Token(Token = "0x60042F2")]
		[Address(RVA = "0x197DE70", Offset = "0x197DE70", VA = "0x197DE70")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60042EC")]
	[Address(RVA = "0x197DBAC", Offset = "0x197DBAC", VA = "0x197DBAC")]
	internal AkAudioInterruptionCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60042ED")]
	[Address(RVA = "0x197DBEC", Offset = "0x197DBEC", VA = "0x197DBEC")]
	public AkAudioInterruptionCallbackInfo()
	{
	}

	[Token(Token = "0x60042EE")]
	[Address(RVA = "0x197DC74", Offset = "0x197DC74", VA = "0x197DC74")]
	internal static IntPtr getCPtr(AkAudioInterruptionCallbackInfo obj)
	{
		return default;
	}

	[Token(Token = "0x60042EF")]
	[Address(RVA = "0x197DCC4", Offset = "0x197DCC4", VA = "0x197DCC4", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60042F0")]
	[Address(RVA = "0x197DCF8", Offset = "0x197DCF8", VA = "0x197DCF8", Slot = "1")]
	~AkAudioInterruptionCallbackInfo()
	{
	}

	[Token(Token = "0x60042F1")]
	[Address(RVA = "0x197DD64", Offset = "0x197DD64", VA = "0x197DD64", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
