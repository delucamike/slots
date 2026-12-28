using System;
using Il2CppDummyDll;

[Token(Token = "0x20009AD")]
public class AkOutputSettings : IDisposable
{
	[Token(Token = "0x400317A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x400317B")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x17000864")]
	public uint audioDeviceShareset
	{
		[Token(Token = "0x60044F0")]
		[Address(RVA = "0xB39008", Offset = "0xB39008", VA = "0xB39008")]
		get
		{
			return default;
		}
		[Token(Token = "0x60044EF")]
		[Address(RVA = "0xB38EE8", Offset = "0xB38EE8", VA = "0xB38EE8")]
		set
		{
		}
	}

	[Token(Token = "0x17000865")]
	public uint idDevice
	{
		[Token(Token = "0x60044F2")]
		[Address(RVA = "0xB39228", Offset = "0xB39228", VA = "0xB39228")]
		get
		{
			return default;
		}
		[Token(Token = "0x60044F1")]
		[Address(RVA = "0xB39108", Offset = "0xB39108", VA = "0xB39108")]
		set
		{
		}
	}

	[Token(Token = "0x17000866")]
	public AkPanningRule ePanningRule
	{
		[Token(Token = "0x60044F4")]
		[Address(RVA = "0xB39448", Offset = "0xB39448", VA = "0xB39448")]
		get
		{
			return default;
		}
		[Token(Token = "0x60044F3")]
		[Address(RVA = "0xB39328", Offset = "0xB39328", VA = "0xB39328")]
		set
		{
		}
	}

	[Token(Token = "0x17000867")]
	public AkChannelConfig channelConfig
	{
		[Token(Token = "0x60044F6")]
		[Address(RVA = "0xB39680", Offset = "0xB39680", VA = "0xB39680")]
		get
		{
			return null;
		}
		[Token(Token = "0x60044F5")]
		[Address(RVA = "0xB39548", Offset = "0xB39548", VA = "0xB39548")]
		set
		{
		}
	}

	[Token(Token = "0x60044E5")]
	[Address(RVA = "0xB38554", Offset = "0xB38554", VA = "0xB38554")]
	internal AkOutputSettings(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60044E6")]
	[Address(RVA = "0xB38594", Offset = "0xB38594", VA = "0xB38594")]
	public AkOutputSettings()
	{
	}

	[Token(Token = "0x60044E7")]
	[Address(RVA = "0xB3869C", Offset = "0xB3869C", VA = "0xB3869C")]
	public AkOutputSettings(string in_szDeviceShareSet, uint in_idDevice, AkChannelConfig in_channelConfig, AkPanningRule in_ePanning)
	{
	}

	[Token(Token = "0x60044E8")]
	[Address(RVA = "0xB3883C", Offset = "0xB3883C", VA = "0xB3883C")]
	public AkOutputSettings(string in_szDeviceShareSet, uint in_idDevice, AkChannelConfig in_channelConfig)
	{
	}

	[Token(Token = "0x60044E9")]
	[Address(RVA = "0xB389C4", Offset = "0xB389C4", VA = "0xB389C4")]
	public AkOutputSettings(string in_szDeviceShareSet, uint in_idDevice)
	{
	}

	[Token(Token = "0x60044EA")]
	[Address(RVA = "0xB38B1C", Offset = "0xB38B1C", VA = "0xB38B1C")]
	public AkOutputSettings(string in_szDeviceShareSet)
	{
	}

	[Token(Token = "0x60044EB")]
	[Address(RVA = "0xB38C5C", Offset = "0xB38C5C", VA = "0xB38C5C")]
	internal static IntPtr getCPtr(AkOutputSettings obj)
	{
		return default;
	}

	[Token(Token = "0x60044EC")]
	[Address(RVA = "0xB38CAC", Offset = "0xB38CAC", VA = "0xB38CAC", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60044ED")]
	[Address(RVA = "0xB38CE0", Offset = "0xB38CE0", VA = "0xB38CE0", Slot = "1")]
	~AkOutputSettings()
	{
	}

	[Token(Token = "0x60044EE")]
	[Address(RVA = "0xB38D4C", Offset = "0xB38D4C", VA = "0xB38D4C", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
