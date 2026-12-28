using System;
using Il2CppDummyDll;

[Token(Token = "0x2000981")]
public class AkChannelConfig : IDisposable
{
	[Token(Token = "0x4003046")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003047")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x170007DA")]
	public uint uNumChannels
	{
		[Token(Token = "0x600433A")]
		[Address(RVA = "0x1986350", Offset = "0x1986350", VA = "0x1986350")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004339")]
		[Address(RVA = "0x19862D0", Offset = "0x19862D0", VA = "0x19862D0")]
		set
		{
		}
	}

	[Token(Token = "0x170007DB")]
	public uint eConfigType
	{
		[Token(Token = "0x600433C")]
		[Address(RVA = "0x1986440", Offset = "0x1986440", VA = "0x1986440")]
		get
		{
			return default;
		}
		[Token(Token = "0x600433B")]
		[Address(RVA = "0x19863C0", Offset = "0x19863C0", VA = "0x19863C0")]
		set
		{
		}
	}

	[Token(Token = "0x170007DC")]
	public uint uChannelMask
	{
		[Token(Token = "0x600433E")]
		[Address(RVA = "0x1986530", Offset = "0x1986530", VA = "0x1986530")]
		get
		{
			return default;
		}
		[Token(Token = "0x600433D")]
		[Address(RVA = "0x19864B0", Offset = "0x19864B0", VA = "0x19864B0")]
		set
		{
		}
	}

	[Token(Token = "0x6004332")]
	[Address(RVA = "0x197B9C4", Offset = "0x197B9C4", VA = "0x197B9C4")]
	internal AkChannelConfig(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6004333")]
	[Address(RVA = "0x1985FFC", Offset = "0x1985FFC", VA = "0x1985FFC")]
	public AkChannelConfig()
	{
	}

	[Token(Token = "0x6004334")]
	[Address(RVA = "0x1986084", Offset = "0x1986084", VA = "0x1986084")]
	public AkChannelConfig(uint in_uNumChannels, uint in_uChannelMask)
	{
	}

	[Token(Token = "0x6004335")]
	[Address(RVA = "0x197B8B4", Offset = "0x197B8B4", VA = "0x197B8B4")]
	internal static IntPtr getCPtr(AkChannelConfig obj)
	{
		return default;
	}

	[Token(Token = "0x6004336")]
	[Address(RVA = "0x1986124", Offset = "0x1986124", VA = "0x1986124", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6004337")]
	[Address(RVA = "0x1986158", Offset = "0x1986158", VA = "0x1986158", Slot = "1")]
	~AkChannelConfig()
	{
	}

	[Token(Token = "0x6004338")]
	[Address(RVA = "0x19861C4", Offset = "0x19861C4", VA = "0x19861C4", Slot = "6")]
	public virtual void Dispose()
	{
	}

	[Token(Token = "0x600433F")]
	[Address(RVA = "0x19865A0", Offset = "0x19865A0", VA = "0x19865A0")]
	public void Clear()
	{
	}

	[Token(Token = "0x6004340")]
	[Address(RVA = "0x1986610", Offset = "0x1986610", VA = "0x1986610")]
	public void SetStandard(uint in_uChannelMask)
	{
	}

	[Token(Token = "0x6004341")]
	[Address(RVA = "0x1986690", Offset = "0x1986690", VA = "0x1986690")]
	public void SetStandardOrAnonymous(uint in_uNumChannels, uint in_uChannelMask)
	{
	}

	[Token(Token = "0x6004342")]
	[Address(RVA = "0x1986718", Offset = "0x1986718", VA = "0x1986718")]
	public void SetAnonymous(uint in_uNumChannels)
	{
	}

	[Token(Token = "0x6004343")]
	[Address(RVA = "0x1986798", Offset = "0x1986798", VA = "0x1986798")]
	public void SetAmbisonic(uint in_uNumChannels)
	{
	}

	[Token(Token = "0x6004344")]
	[Address(RVA = "0x1986818", Offset = "0x1986818", VA = "0x1986818")]
	public bool IsValid()
	{
		return default;
	}

	[Token(Token = "0x6004345")]
	[Address(RVA = "0x1986888", Offset = "0x1986888", VA = "0x1986888")]
	public uint Serialize()
	{
		return default;
	}

	[Token(Token = "0x6004346")]
	[Address(RVA = "0x19868F8", Offset = "0x19868F8", VA = "0x19868F8")]
	public void Deserialize(uint in_uChannelConfig)
	{
	}

	[Token(Token = "0x6004347")]
	[Address(RVA = "0x1986978", Offset = "0x1986978", VA = "0x1986978")]
	public AkChannelConfig RemoveLFE()
	{
		return null;
	}

	[Token(Token = "0x6004348")]
	[Address(RVA = "0x1986A20", Offset = "0x1986A20", VA = "0x1986A20")]
	public AkChannelConfig RemoveCenter()
	{
		return null;
	}

	[Token(Token = "0x6004349")]
	[Address(RVA = "0x1986AC8", Offset = "0x1986AC8", VA = "0x1986AC8")]
	public bool IsChannelConfigSupported()
	{
		return default;
	}
}
