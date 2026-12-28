using System;
using Il2CppDummyDll;

[Token(Token = "0x200096F")]
public class AkThreadProperties : IDisposable
{
	[Token(Token = "0x4002FFD")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4002FFE")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x170007C3")]
	public int nPriority
	{
		[Token(Token = "0x60042B7")]
		[Address(RVA = "0x18C60CC", Offset = "0x18C60CC", VA = "0x18C60CC")]
		get
		{
			return default;
		}
		[Token(Token = "0x60042B6")]
		[Address(RVA = "0x18C604C", Offset = "0x18C604C", VA = "0x18C604C")]
		set
		{
		}
	}

	[Token(Token = "0x170007C4")]
	public uint uStackSize
	{
		[Token(Token = "0x60042B9")]
		[Address(RVA = "0x18C61BC", Offset = "0x18C61BC", VA = "0x18C61BC")]
		get
		{
			return default;
		}
		[Token(Token = "0x60042B8")]
		[Address(RVA = "0x18C613C", Offset = "0x18C613C", VA = "0x18C613C")]
		set
		{
		}
	}

	[Token(Token = "0x170007C5")]
	public int uSchedPolicy
	{
		[Token(Token = "0x60042BB")]
		[Address(RVA = "0x18C62AC", Offset = "0x18C62AC", VA = "0x18C62AC")]
		get
		{
			return default;
		}
		[Token(Token = "0x60042BA")]
		[Address(RVA = "0x18C622C", Offset = "0x18C622C", VA = "0x18C622C")]
		set
		{
		}
	}

	[Token(Token = "0x170007C6")]
	public uint dwAffinityMask
	{
		[Token(Token = "0x60042BD")]
		[Address(RVA = "0x18C639C", Offset = "0x18C639C", VA = "0x18C639C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60042BC")]
		[Address(RVA = "0x18C631C", Offset = "0x18C631C", VA = "0x18C631C")]
		set
		{
		}
	}

	[Token(Token = "0x60042B0")]
	[Address(RVA = "0x18C5D88", Offset = "0x18C5D88", VA = "0x18C5D88")]
	internal AkThreadProperties(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60042B1")]
	[Address(RVA = "0x18C5DC8", Offset = "0x18C5DC8", VA = "0x18C5DC8")]
	public AkThreadProperties()
	{
	}

	[Token(Token = "0x60042B2")]
	[Address(RVA = "0x18C5E50", Offset = "0x18C5E50", VA = "0x18C5E50")]
	internal static IntPtr getCPtr(AkThreadProperties obj)
	{
		return default;
	}

	[Token(Token = "0x60042B3")]
	[Address(RVA = "0x18C5EA0", Offset = "0x18C5EA0", VA = "0x18C5EA0", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60042B4")]
	[Address(RVA = "0x18C5ED4", Offset = "0x18C5ED4", VA = "0x18C5ED4", Slot = "1")]
	~AkThreadProperties()
	{
	}

	[Token(Token = "0x60042B5")]
	[Address(RVA = "0x18C5F40", Offset = "0x18C5F40", VA = "0x18C5F40", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
