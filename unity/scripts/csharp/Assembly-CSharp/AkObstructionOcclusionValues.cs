using System;
using Il2CppDummyDll;

[Token(Token = "0x20009AC")]
public class AkObstructionOcclusionValues : IDisposable
{
	[Token(Token = "0x4003178")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003179")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x17000862")]
	public float occlusion
	{
		[Token(Token = "0x60044E2")]
		[Address(RVA = "0xB38234", Offset = "0xB38234", VA = "0xB38234")]
		get
		{
			return default;
		}
		[Token(Token = "0x60044E1")]
		[Address(RVA = "0xB38114", Offset = "0xB38114", VA = "0xB38114")]
		set
		{
		}
	}

	[Token(Token = "0x17000863")]
	public float obstruction
	{
		[Token(Token = "0x60044E4")]
		[Address(RVA = "0xB38454", Offset = "0xB38454", VA = "0xB38454")]
		get
		{
			return default;
		}
		[Token(Token = "0x60044E3")]
		[Address(RVA = "0xB38334", Offset = "0xB38334", VA = "0xB38334")]
		set
		{
		}
	}

	[Token(Token = "0x60044DB")]
	[Address(RVA = "0xB37D40", Offset = "0xB37D40", VA = "0xB37D40")]
	internal AkObstructionOcclusionValues(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60044DC")]
	[Address(RVA = "0xB37D80", Offset = "0xB37D80", VA = "0xB37D80")]
	public AkObstructionOcclusionValues()
	{
	}

	[Token(Token = "0x60044DD")]
	[Address(RVA = "0xB37E88", Offset = "0xB37E88", VA = "0xB37E88")]
	internal static IntPtr getCPtr(AkObstructionOcclusionValues obj)
	{
		return default;
	}

	[Token(Token = "0x60044DE")]
	[Address(RVA = "0xB37ED8", Offset = "0xB37ED8", VA = "0xB37ED8", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60044DF")]
	[Address(RVA = "0xB37F0C", Offset = "0xB37F0C", VA = "0xB37F0C", Slot = "1")]
	~AkObstructionOcclusionValues()
	{
	}

	[Token(Token = "0x60044E0")]
	[Address(RVA = "0xB37F78", Offset = "0xB37F78", VA = "0xB37F78", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
