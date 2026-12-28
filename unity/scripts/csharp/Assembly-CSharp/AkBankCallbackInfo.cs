using System;
using Il2CppDummyDll;

[Token(Token = "0x200097B")]
public class AkBankCallbackInfo : IDisposable
{
	[Token(Token = "0x400301F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003020")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x170007D4")]
	public uint bankID
	{
		[Token(Token = "0x600431A")]
		[Address(RVA = "0x1980EC4", Offset = "0x1980EC4", VA = "0x1980EC4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007D5")]
	public IntPtr inMemoryBankPtr
	{
		[Token(Token = "0x600431B")]
		[Address(RVA = "0x1980F34", Offset = "0x1980F34", VA = "0x1980F34")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007D6")]
	public AKRESULT loadResult
	{
		[Token(Token = "0x600431C")]
		[Address(RVA = "0x1980FA4", Offset = "0x1980FA4", VA = "0x1980FA4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007D7")]
	public int memPoolId
	{
		[Token(Token = "0x600431D")]
		[Address(RVA = "0x1981014", Offset = "0x1981014", VA = "0x1981014")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6004314")]
	[Address(RVA = "0x1980C00", Offset = "0x1980C00", VA = "0x1980C00")]
	internal AkBankCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6004315")]
	[Address(RVA = "0x1980C40", Offset = "0x1980C40", VA = "0x1980C40")]
	public AkBankCallbackInfo()
	{
	}

	[Token(Token = "0x6004316")]
	[Address(RVA = "0x1980CC8", Offset = "0x1980CC8", VA = "0x1980CC8")]
	internal static IntPtr getCPtr(AkBankCallbackInfo obj)
	{
		return default;
	}

	[Token(Token = "0x6004317")]
	[Address(RVA = "0x1980D18", Offset = "0x1980D18", VA = "0x1980D18", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6004318")]
	[Address(RVA = "0x1980D4C", Offset = "0x1980D4C", VA = "0x1980D4C", Slot = "1")]
	~AkBankCallbackInfo()
	{
	}

	[Token(Token = "0x6004319")]
	[Address(RVA = "0x1980DB8", Offset = "0x1980DB8", VA = "0x1980DB8", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
