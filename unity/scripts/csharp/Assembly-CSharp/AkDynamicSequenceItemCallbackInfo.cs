using System;
using Il2CppDummyDll;

[Token(Token = "0x200098A")]
public class AkDynamicSequenceItemCallbackInfo : AkCallbackInfo
{
	[Token(Token = "0x4003069")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr swigCPtr;

	[Token(Token = "0x170007EF")]
	public uint playingID
	{
		[Token(Token = "0x6004381")]
		[Address(RVA = "0x1988E24", Offset = "0x1988E24", VA = "0x1988E24")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007F0")]
	public uint audioNodeID
	{
		[Token(Token = "0x6004382")]
		[Address(RVA = "0x1988E94", Offset = "0x1988E94", VA = "0x1988E94")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007F1")]
	public IntPtr pCustomInfo
	{
		[Token(Token = "0x6004383")]
		[Address(RVA = "0x1988F04", Offset = "0x1988F04", VA = "0x1988F04")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600437B")]
	[Address(RVA = "0x198533C", Offset = "0x198533C", VA = "0x198533C")]
	internal AkDynamicSequenceItemCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x600437C")]
	[Address(RVA = "0x1988B4C", Offset = "0x1988B4C", VA = "0x1988B4C")]
	public AkDynamicSequenceItemCallbackInfo()
	{
	}

	[Token(Token = "0x600437D")]
	[Address(RVA = "0x1988BC4", Offset = "0x1988BC4", VA = "0x1988BC4")]
	internal static IntPtr getCPtr(AkDynamicSequenceItemCallbackInfo obj)
	{
		return default;
	}

	[Token(Token = "0x600437E")]
	[Address(RVA = "0x1988C14", Offset = "0x1988C14", VA = "0x1988C14", Slot = "5")]
	internal override void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x600437F")]
	[Address(RVA = "0x1988CAC", Offset = "0x1988CAC", VA = "0x1988CAC", Slot = "1")]
	~AkDynamicSequenceItemCallbackInfo()
	{
	}

	[Token(Token = "0x6004380")]
	[Address(RVA = "0x1988D10", Offset = "0x1988D10", VA = "0x1988D10", Slot = "6")]
	public override void Dispose()
	{
	}
}
