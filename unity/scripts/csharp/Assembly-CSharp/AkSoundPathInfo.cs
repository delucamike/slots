using System;
using Il2CppDummyDll;

[Token(Token = "0x20009BF")]
public class AkSoundPathInfo : IDisposable
{
	[Token(Token = "0x4003201")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003202")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x17000899")]
	public AkVector imageSource
	{
		[Token(Token = "0x60045C0")]
		[Address(RVA = "0x18C16F0", Offset = "0x18C16F0", VA = "0x18C16F0")]
		get
		{
			return null;
		}
		[Token(Token = "0x60045BF")]
		[Address(RVA = "0x18C15EC", Offset = "0x18C15EC", VA = "0x18C15EC")]
		set
		{
		}
	}

	[Token(Token = "0x1700089A")]
	public uint numReflections
	{
		[Token(Token = "0x60045C2")]
		[Address(RVA = "0x18C1870", Offset = "0x18C1870", VA = "0x18C1870")]
		get
		{
			return default;
		}
		[Token(Token = "0x60045C1")]
		[Address(RVA = "0x18C17F0", Offset = "0x18C17F0", VA = "0x18C17F0")]
		set
		{
		}
	}

	[Token(Token = "0x1700089B")]
	public AkVector occlusionPoint
	{
		[Token(Token = "0x60045C4")]
		[Address(RVA = "0x18C1994", Offset = "0x18C1994", VA = "0x18C1994")]
		get
		{
			return null;
		}
		[Token(Token = "0x60045C3")]
		[Address(RVA = "0x18C18E0", Offset = "0x18C18E0", VA = "0x18C18E0")]
		set
		{
		}
	}

	[Token(Token = "0x1700089C")]
	public bool isOccluded
	{
		[Token(Token = "0x60045C6")]
		[Address(RVA = "0x18C1AD4", Offset = "0x18C1AD4", VA = "0x18C1AD4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60045C5")]
		[Address(RVA = "0x18C1A54", Offset = "0x18C1A54", VA = "0x18C1A54")]
		set
		{
		}
	}

	[Token(Token = "0x60045B9")]
	[Address(RVA = "0x18C1328", Offset = "0x18C1328", VA = "0x18C1328")]
	internal AkSoundPathInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60045BA")]
	[Address(RVA = "0x18C1368", Offset = "0x18C1368", VA = "0x18C1368")]
	public AkSoundPathInfo()
	{
	}

	[Token(Token = "0x60045BB")]
	[Address(RVA = "0x18C13F0", Offset = "0x18C13F0", VA = "0x18C13F0")]
	internal static IntPtr getCPtr(AkSoundPathInfo obj)
	{
		return default;
	}

	[Token(Token = "0x60045BC")]
	[Address(RVA = "0x18C1440", Offset = "0x18C1440", VA = "0x18C1440", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60045BD")]
	[Address(RVA = "0x18C1474", Offset = "0x18C1474", VA = "0x18C1474", Slot = "1")]
	~AkSoundPathInfo()
	{
	}

	[Token(Token = "0x60045BE")]
	[Address(RVA = "0x18C14E0", Offset = "0x18C14E0", VA = "0x18C14E0", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
