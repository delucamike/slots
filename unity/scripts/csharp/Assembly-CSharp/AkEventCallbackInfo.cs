using System;
using Il2CppDummyDll;

[Token(Token = "0x200098D")]
public class AkEventCallbackInfo : AkCallbackInfo
{
	[Token(Token = "0x400306F")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr swigCPtr;

	[Token(Token = "0x170007F9")]
	public uint playingID
	{
		[Token(Token = "0x600439E")]
		[Address(RVA = "0x197D0EC", Offset = "0x197D0EC", VA = "0x197D0EC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007FA")]
	public uint eventID
	{
		[Token(Token = "0x600439F")]
		[Address(RVA = "0x198A65C", Offset = "0x198A65C", VA = "0x198A65C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6004398")]
	[Address(RVA = "0x198529C", Offset = "0x198529C", VA = "0x198529C")]
	internal AkEventCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6004399")]
	[Address(RVA = "0x198A594", Offset = "0x198A594", VA = "0x198A594")]
	public AkEventCallbackInfo()
	{
	}

	[Token(Token = "0x600439A")]
	[Address(RVA = "0x198A60C", Offset = "0x198A60C", VA = "0x198A60C")]
	internal static IntPtr getCPtr(AkEventCallbackInfo obj)
	{
		return default;
	}

	[Token(Token = "0x600439B")]
	[Address(RVA = "0x1988584", Offset = "0x1988584", VA = "0x1988584", Slot = "5")]
	internal override void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x600439C")]
	[Address(RVA = "0x1988690", Offset = "0x1988690", VA = "0x1988690", Slot = "1")]
	~AkEventCallbackInfo()
	{
	}

	[Token(Token = "0x600439D")]
	[Address(RVA = "0x1988808", Offset = "0x1988808", VA = "0x1988808", Slot = "6")]
	public override void Dispose()
	{
	}
}
