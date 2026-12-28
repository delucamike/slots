using System;
using Il2CppDummyDll;

[Token(Token = "0x20009B7")]
public class AkPropagationPathInfo : IDisposable
{
	[Token(Token = "0x4003198")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003199")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x400319A")]
	public const uint kMaxNodes = 8u;

	[Token(Token = "0x1700087D")]
	public AkVector nodePoint
	{
		[Token(Token = "0x6004563")]
		[Address(RVA = "0xB424E8", Offset = "0xB424E8", VA = "0xB424E8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6004562")]
		[Address(RVA = "0xB423B0", Offset = "0xB423B0", VA = "0xB423B0")]
		set
		{
		}
	}

	[Token(Token = "0x1700087E")]
	public uint numNodes
	{
		[Token(Token = "0x6004565")]
		[Address(RVA = "0xB42758", Offset = "0xB42758", VA = "0xB42758")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004564")]
		[Address(RVA = "0xB42638", Offset = "0xB42638", VA = "0xB42638")]
		set
		{
		}
	}

	[Token(Token = "0x1700087F")]
	public float length
	{
		[Token(Token = "0x6004567")]
		[Address(RVA = "0xB42978", Offset = "0xB42978", VA = "0xB42978")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004566")]
		[Address(RVA = "0xB42858", Offset = "0xB42858", VA = "0xB42858")]
		set
		{
		}
	}

	[Token(Token = "0x17000880")]
	public float gain
	{
		[Token(Token = "0x6004569")]
		[Address(RVA = "0xB42B98", Offset = "0xB42B98", VA = "0xB42B98")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004568")]
		[Address(RVA = "0xB42A78", Offset = "0xB42A78", VA = "0xB42A78")]
		set
		{
		}
	}

	[Token(Token = "0x17000881")]
	public float dryDiffractionAngle
	{
		[Token(Token = "0x600456B")]
		[Address(RVA = "0xB42DB8", Offset = "0xB42DB8", VA = "0xB42DB8")]
		get
		{
			return default;
		}
		[Token(Token = "0x600456A")]
		[Address(RVA = "0xB42C98", Offset = "0xB42C98", VA = "0xB42C98")]
		set
		{
		}
	}

	[Token(Token = "0x17000882")]
	public float wetDiffractionAngle
	{
		[Token(Token = "0x600456D")]
		[Address(RVA = "0xB42FD8", Offset = "0xB42FD8", VA = "0xB42FD8")]
		get
		{
			return default;
		}
		[Token(Token = "0x600456C")]
		[Address(RVA = "0xB42EB8", Offset = "0xB42EB8", VA = "0xB42EB8")]
		set
		{
		}
	}

	[Token(Token = "0x600455C")]
	[Address(RVA = "0xB41FDC", Offset = "0xB41FDC", VA = "0xB41FDC")]
	internal AkPropagationPathInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x600455D")]
	[Address(RVA = "0xB4201C", Offset = "0xB4201C", VA = "0xB4201C")]
	public AkPropagationPathInfo()
	{
	}

	[Token(Token = "0x600455E")]
	[Address(RVA = "0xB42124", Offset = "0xB42124", VA = "0xB42124")]
	internal static IntPtr getCPtr(AkPropagationPathInfo obj)
	{
		return default;
	}

	[Token(Token = "0x600455F")]
	[Address(RVA = "0xB42174", Offset = "0xB42174", VA = "0xB42174", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6004560")]
	[Address(RVA = "0xB421A8", Offset = "0xB421A8", VA = "0xB421A8", Slot = "1")]
	~AkPropagationPathInfo()
	{
	}

	[Token(Token = "0x6004561")]
	[Address(RVA = "0xB42214", Offset = "0xB42214", VA = "0xB42214", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
