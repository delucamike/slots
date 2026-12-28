using System;
using Il2CppDummyDll;

[Token(Token = "0x2000996")]
public class AkMemSettings : IDisposable
{
	[Token(Token = "0x4003089")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x400308A")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x17000819")]
	public uint uMaxNumPools
	{
		[Token(Token = "0x6004410")]
		[Address(RVA = "0x1994310", Offset = "0x1994310", VA = "0x1994310")]
		get
		{
			return default;
		}
		[Token(Token = "0x600440F")]
		[Address(RVA = "0x1994290", Offset = "0x1994290", VA = "0x1994290")]
		set
		{
		}
	}

	[Token(Token = "0x1700081A")]
	public uint uDebugFlags
	{
		[Token(Token = "0x6004412")]
		[Address(RVA = "0x1994400", Offset = "0x1994400", VA = "0x1994400")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004411")]
		[Address(RVA = "0x1994380", Offset = "0x1994380", VA = "0x1994380")]
		set
		{
		}
	}

	[Token(Token = "0x6004409")]
	[Address(RVA = "0x1993FCC", Offset = "0x1993FCC", VA = "0x1993FCC")]
	internal AkMemSettings(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x600440A")]
	[Address(RVA = "0x199400C", Offset = "0x199400C", VA = "0x199400C")]
	public AkMemSettings()
	{
	}

	[Token(Token = "0x600440B")]
	[Address(RVA = "0x1994094", Offset = "0x1994094", VA = "0x1994094")]
	internal static IntPtr getCPtr(AkMemSettings obj)
	{
		return default;
	}

	[Token(Token = "0x600440C")]
	[Address(RVA = "0x19940E4", Offset = "0x19940E4", VA = "0x19940E4", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x600440D")]
	[Address(RVA = "0x1994118", Offset = "0x1994118", VA = "0x1994118", Slot = "1")]
	~AkMemSettings()
	{
	}

	[Token(Token = "0x600440E")]
	[Address(RVA = "0x1994184", Offset = "0x1994184", VA = "0x1994184", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
