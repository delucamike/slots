using System;
using Il2CppDummyDll;

[Token(Token = "0x2000979")]
public class AkAudioSourceChangeCallbackInfo : IDisposable
{
	[Token(Token = "0x400301B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x400301C")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x170007D0")]
	public bool bOtherAudioPlaying
	{
		[Token(Token = "0x6004303")]
		[Address(RVA = "0x197F468", Offset = "0x197F468", VA = "0x197F468")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60042FD")]
	[Address(RVA = "0x197F1A4", Offset = "0x197F1A4", VA = "0x197F1A4")]
	internal AkAudioSourceChangeCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60042FE")]
	[Address(RVA = "0x197F1E4", Offset = "0x197F1E4", VA = "0x197F1E4")]
	public AkAudioSourceChangeCallbackInfo()
	{
	}

	[Token(Token = "0x60042FF")]
	[Address(RVA = "0x197F26C", Offset = "0x197F26C", VA = "0x197F26C")]
	internal static IntPtr getCPtr(AkAudioSourceChangeCallbackInfo obj)
	{
		return default;
	}

	[Token(Token = "0x6004300")]
	[Address(RVA = "0x197F2BC", Offset = "0x197F2BC", VA = "0x197F2BC", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6004301")]
	[Address(RVA = "0x197F2F0", Offset = "0x197F2F0", VA = "0x197F2F0", Slot = "1")]
	~AkAudioSourceChangeCallbackInfo()
	{
	}

	[Token(Token = "0x6004302")]
	[Address(RVA = "0x197F35C", Offset = "0x197F35C", VA = "0x197F35C", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
