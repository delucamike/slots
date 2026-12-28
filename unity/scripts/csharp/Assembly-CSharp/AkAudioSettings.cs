using System;
using Il2CppDummyDll;

[Token(Token = "0x2000978")]
public class AkAudioSettings : IDisposable
{
	[Token(Token = "0x4003019")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x400301A")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x170007CE")]
	public uint uNumSamplesPerFrame
	{
		[Token(Token = "0x60042FA")]
		[Address(RVA = "0x197F044", Offset = "0x197F044", VA = "0x197F044")]
		get
		{
			return default;
		}
		[Token(Token = "0x60042F9")]
		[Address(RVA = "0x197EFC4", Offset = "0x197EFC4", VA = "0x197EFC4")]
		set
		{
		}
	}

	[Token(Token = "0x170007CF")]
	public uint uNumSamplesPerSecond
	{
		[Token(Token = "0x60042FC")]
		[Address(RVA = "0x197F134", Offset = "0x197F134", VA = "0x197F134")]
		get
		{
			return default;
		}
		[Token(Token = "0x60042FB")]
		[Address(RVA = "0x197F0B4", Offset = "0x197F0B4", VA = "0x197F0B4")]
		set
		{
		}
	}

	[Token(Token = "0x60042F3")]
	[Address(RVA = "0x197ED00", Offset = "0x197ED00", VA = "0x197ED00")]
	internal AkAudioSettings(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60042F4")]
	[Address(RVA = "0x197ED40", Offset = "0x197ED40", VA = "0x197ED40")]
	public AkAudioSettings()
	{
	}

	[Token(Token = "0x60042F5")]
	[Address(RVA = "0x197EDC8", Offset = "0x197EDC8", VA = "0x197EDC8")]
	internal static IntPtr getCPtr(AkAudioSettings obj)
	{
		return default;
	}

	[Token(Token = "0x60042F6")]
	[Address(RVA = "0x197EE18", Offset = "0x197EE18", VA = "0x197EE18", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60042F7")]
	[Address(RVA = "0x197EE4C", Offset = "0x197EE4C", VA = "0x197EE4C", Slot = "1")]
	~AkAudioSettings()
	{
	}

	[Token(Token = "0x60042F8")]
	[Address(RVA = "0x197EEB8", Offset = "0x197EEB8", VA = "0x197EEB8", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
