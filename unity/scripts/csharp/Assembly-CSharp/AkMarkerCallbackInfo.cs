using System;
using Il2CppDummyDll;

[Token(Token = "0x2000995")]
public class AkMarkerCallbackInfo : AkEventCallbackInfo
{
	[Token(Token = "0x4003088")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr swigCPtr;

	[Token(Token = "0x17000816")]
	public uint uIdentifier
	{
		[Token(Token = "0x6004406")]
		[Address(RVA = "0x1993580", Offset = "0x1993580", VA = "0x1993580")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000817")]
	public uint uPosition
	{
		[Token(Token = "0x6004407")]
		[Address(RVA = "0x19935F0", Offset = "0x19935F0", VA = "0x19935F0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000818")]
	public string strLabel
	{
		[Token(Token = "0x6004408")]
		[Address(RVA = "0x1993660", Offset = "0x1993660", VA = "0x1993660")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6004400")]
	[Address(RVA = "0x1985470", Offset = "0x1985470", VA = "0x1985470")]
	internal AkMarkerCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6004401")]
	[Address(RVA = "0x19932A4", Offset = "0x19932A4", VA = "0x19932A4")]
	public AkMarkerCallbackInfo()
	{
	}

	[Token(Token = "0x6004402")]
	[Address(RVA = "0x199331C", Offset = "0x199331C", VA = "0x199331C")]
	internal static IntPtr getCPtr(AkMarkerCallbackInfo obj)
	{
		return default;
	}

	[Token(Token = "0x6004403")]
	[Address(RVA = "0x199336C", Offset = "0x199336C", VA = "0x199336C", Slot = "5")]
	internal override void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6004404")]
	[Address(RVA = "0x19933F8", Offset = "0x19933F8", VA = "0x19933F8", Slot = "1")]
	~AkMarkerCallbackInfo()
	{
	}

	[Token(Token = "0x6004405")]
	[Address(RVA = "0x199346C", Offset = "0x199346C", VA = "0x199346C", Slot = "6")]
	public override void Dispose()
	{
	}
}
