using System;
using Il2CppDummyDll;

[Token(Token = "0x2000989")]
public class AkDurationCallbackInfo : AkEventCallbackInfo
{
	[Token(Token = "0x4003068")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr swigCPtr;

	[Token(Token = "0x170007EA")]
	public float fDuration
	{
		[Token(Token = "0x6004376")]
		[Address(RVA = "0x198891C", Offset = "0x198891C", VA = "0x198891C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007EB")]
	public float fEstimatedDuration
	{
		[Token(Token = "0x6004377")]
		[Address(RVA = "0x198898C", Offset = "0x198898C", VA = "0x198898C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007EC")]
	public uint audioNodeID
	{
		[Token(Token = "0x6004378")]
		[Address(RVA = "0x19889FC", Offset = "0x19889FC", VA = "0x19889FC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007ED")]
	public uint mediaID
	{
		[Token(Token = "0x6004379")]
		[Address(RVA = "0x1988A6C", Offset = "0x1988A6C", VA = "0x1988A6C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007EE")]
	public bool bStreaming
	{
		[Token(Token = "0x600437A")]
		[Address(RVA = "0x1988ADC", Offset = "0x1988ADC", VA = "0x1988ADC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6004370")]
	[Address(RVA = "0x1985504", Offset = "0x1985504", VA = "0x1985504")]
	internal AkDurationCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6004371")]
	[Address(RVA = "0x1988430", Offset = "0x1988430", VA = "0x1988430")]
	public AkDurationCallbackInfo()
	{
	}

	[Token(Token = "0x6004372")]
	[Address(RVA = "0x19884A8", Offset = "0x19884A8", VA = "0x19884A8")]
	internal static IntPtr getCPtr(AkDurationCallbackInfo obj)
	{
		return default;
	}

	[Token(Token = "0x6004373")]
	[Address(RVA = "0x19884F8", Offset = "0x19884F8", VA = "0x19884F8", Slot = "5")]
	internal override void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6004374")]
	[Address(RVA = "0x198861C", Offset = "0x198861C", VA = "0x198861C", Slot = "1")]
	~AkDurationCallbackInfo()
	{
	}

	[Token(Token = "0x6004375")]
	[Address(RVA = "0x19886F4", Offset = "0x19886F4", VA = "0x19886F4", Slot = "6")]
	public override void Dispose()
	{
	}
}
