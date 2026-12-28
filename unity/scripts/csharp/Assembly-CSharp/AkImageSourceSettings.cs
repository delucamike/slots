using System;
using Il2CppDummyDll;

[Token(Token = "0x2000992")]
public class AkImageSourceSettings : IDisposable
{
	[Token(Token = "0x4003082")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003083")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x17000804")]
	public AkImageSourceParams params_
	{
		[Token(Token = "0x60043CC")]
		[Address(RVA = "0x1990664", Offset = "0x1990664", VA = "0x1990664")]
		get
		{
			return null;
		}
		[Token(Token = "0x60043CB")]
		[Address(RVA = "0x19905B0", Offset = "0x19905B0", VA = "0x19905B0")]
		set
		{
		}
	}

	[Token(Token = "0x60043C2")]
	[Address(RVA = "0x1990124", Offset = "0x1990124", VA = "0x1990124")]
	internal AkImageSourceSettings(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60043C3")]
	[Address(RVA = "0x1990164", Offset = "0x1990164", VA = "0x1990164")]
	public AkImageSourceSettings()
	{
	}

	[Token(Token = "0x60043C4")]
	[Address(RVA = "0x19901EC", Offset = "0x19901EC", VA = "0x19901EC")]
	public AkImageSourceSettings(AkVector in_sourcePosition, float in_fDistanceScalingFactor, float in_fLevel)
	{
	}

	[Token(Token = "0x60043C5")]
	[Address(RVA = "0x19902B4", Offset = "0x19902B4", VA = "0x19902B4")]
	internal static IntPtr getCPtr(AkImageSourceSettings obj)
	{
		return default;
	}

	[Token(Token = "0x60043C6")]
	[Address(RVA = "0x1990304", Offset = "0x1990304", VA = "0x1990304", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60043C7")]
	[Address(RVA = "0x1990338", Offset = "0x1990338", VA = "0x1990338", Slot = "1")]
	~AkImageSourceSettings()
	{
	}

	[Token(Token = "0x60043C8")]
	[Address(RVA = "0x19903A4", Offset = "0x19903A4", VA = "0x19903A4", Slot = "6")]
	public virtual void Dispose()
	{
	}

	[Token(Token = "0x60043C9")]
	[Address(RVA = "0x19904B0", Offset = "0x19904B0", VA = "0x19904B0")]
	public void SetOneTexture(uint in_texture)
	{
	}

	[Token(Token = "0x60043CA")]
	[Address(RVA = "0x1990530", Offset = "0x1990530", VA = "0x1990530")]
	public void SetName(string in_pName)
	{
	}
}
