using System;
using Il2CppDummyDll;

[Token(Token = "0x2000991")]
public class AkImageSourceParams : IDisposable
{
	[Token(Token = "0x4003080")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003081")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x17000801")]
	public AkVector sourcePosition
	{
		[Token(Token = "0x60043BD")]
		[Address(RVA = "0x198FE84", Offset = "0x198FE84", VA = "0x198FE84")]
		get
		{
			return null;
		}
		[Token(Token = "0x60043BC")]
		[Address(RVA = "0x198FDEC", Offset = "0x198FDEC", VA = "0x198FDEC")]
		set
		{
		}
	}

	[Token(Token = "0x17000802")]
	public float fDistanceScalingFactor
	{
		[Token(Token = "0x60043BF")]
		[Address(RVA = "0x198FFC4", Offset = "0x198FFC4", VA = "0x198FFC4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60043BE")]
		[Address(RVA = "0x198FF44", Offset = "0x198FF44", VA = "0x198FF44")]
		set
		{
		}
	}

	[Token(Token = "0x17000803")]
	public float fLevel
	{
		[Token(Token = "0x60043C1")]
		[Address(RVA = "0x19900B4", Offset = "0x19900B4", VA = "0x19900B4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60043C0")]
		[Address(RVA = "0x1990034", Offset = "0x1990034", VA = "0x1990034")]
		set
		{
		}
	}

	[Token(Token = "0x60043B5")]
	[Address(RVA = "0x198FA60", Offset = "0x198FA60", VA = "0x198FA60")]
	internal AkImageSourceParams(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60043B6")]
	[Address(RVA = "0x198FAA0", Offset = "0x198FAA0", VA = "0x198FAA0")]
	public AkImageSourceParams()
	{
	}

	[Token(Token = "0x60043B7")]
	[Address(RVA = "0x198FB28", Offset = "0x198FB28", VA = "0x198FB28")]
	public AkImageSourceParams(AkVector in_sourcePosition, float in_fDistanceScalingFactor, float in_fLevel)
	{
	}

	[Token(Token = "0x60043B8")]
	[Address(RVA = "0x198FBF0", Offset = "0x198FBF0", VA = "0x198FBF0")]
	internal static IntPtr getCPtr(AkImageSourceParams obj)
	{
		return default;
	}

	[Token(Token = "0x60043B9")]
	[Address(RVA = "0x198FC40", Offset = "0x198FC40", VA = "0x198FC40", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60043BA")]
	[Address(RVA = "0x198FC74", Offset = "0x198FC74", VA = "0x198FC74", Slot = "1")]
	~AkImageSourceParams()
	{
	}

	[Token(Token = "0x60043BB")]
	[Address(RVA = "0x198FCE0", Offset = "0x198FCE0", VA = "0x198FCE0", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
