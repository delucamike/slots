using System;
using Il2CppDummyDll;

[Token(Token = "0x200096C")]
public class AkPlatformInitSettings : IDisposable
{
	[Token(Token = "0x4002EB7")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4002EB8")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x170007AD")]
	public AkThreadProperties threadLEngine
	{
		[Token(Token = "0x6003D54")]
		[Address(RVA = "0xB39CDC", Offset = "0xB39CDC", VA = "0xB39CDC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003D53")]
		[Address(RVA = "0xB39BA4", Offset = "0xB39BA4", VA = "0xB39BA4")]
		set
		{
		}
	}

	[Token(Token = "0x170007AE")]
	public AkThreadProperties threadBankManager
	{
		[Token(Token = "0x6003D56")]
		[Address(RVA = "0xB39F64", Offset = "0xB39F64", VA = "0xB39F64")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003D55")]
		[Address(RVA = "0xB39E2C", Offset = "0xB39E2C", VA = "0xB39E2C")]
		set
		{
		}
	}

	[Token(Token = "0x170007AF")]
	public AkThreadProperties threadMonitor
	{
		[Token(Token = "0x6003D58")]
		[Address(RVA = "0xB3A1EC", Offset = "0xB3A1EC", VA = "0xB3A1EC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003D57")]
		[Address(RVA = "0xB3A0B4", Offset = "0xB3A0B4", VA = "0xB3A0B4")]
		set
		{
		}
	}

	[Token(Token = "0x170007B0")]
	public float fLEngineDefaultPoolRatioThreshold
	{
		[Token(Token = "0x6003D5A")]
		[Address(RVA = "0xB3A45C", Offset = "0xB3A45C", VA = "0xB3A45C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003D59")]
		[Address(RVA = "0xB3A33C", Offset = "0xB3A33C", VA = "0xB3A33C")]
		set
		{
		}
	}

	[Token(Token = "0x170007B1")]
	public uint uLEngineDefaultPoolSize
	{
		[Token(Token = "0x6003D5C")]
		[Address(RVA = "0xB3A67C", Offset = "0xB3A67C", VA = "0xB3A67C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003D5B")]
		[Address(RVA = "0xB3A55C", Offset = "0xB3A55C", VA = "0xB3A55C")]
		set
		{
		}
	}

	[Token(Token = "0x170007B2")]
	public uint uSampleRate
	{
		[Token(Token = "0x6003D5E")]
		[Address(RVA = "0xB3A89C", Offset = "0xB3A89C", VA = "0xB3A89C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003D5D")]
		[Address(RVA = "0xB3A77C", Offset = "0xB3A77C", VA = "0xB3A77C")]
		set
		{
		}
	}

	[Token(Token = "0x170007B3")]
	public ushort uNumRefillsInVoice
	{
		[Token(Token = "0x6003D60")]
		[Address(RVA = "0xB3AABC", Offset = "0xB3AABC", VA = "0xB3AABC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003D5F")]
		[Address(RVA = "0xB3A99C", Offset = "0xB3A99C", VA = "0xB3A99C")]
		set
		{
		}
	}

	[Token(Token = "0x170007B4")]
	public uint uChannelMask
	{
		[Token(Token = "0x6003D62")]
		[Address(RVA = "0xB3ACDC", Offset = "0xB3ACDC", VA = "0xB3ACDC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003D61")]
		[Address(RVA = "0xB3ABBC", Offset = "0xB3ABBC", VA = "0xB3ABBC")]
		set
		{
		}
	}

	[Token(Token = "0x170007B5")]
	public bool bRoundFrameSizeToHWSize
	{
		[Token(Token = "0x6003D64")]
		[Address(RVA = "0xB3AEFC", Offset = "0xB3AEFC", VA = "0xB3AEFC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003D63")]
		[Address(RVA = "0xB3ADDC", Offset = "0xB3ADDC", VA = "0xB3ADDC")]
		set
		{
		}
	}

	[Token(Token = "0x6003D4D")]
	[Address(RVA = "0xB397D0", Offset = "0xB397D0", VA = "0xB397D0")]
	internal AkPlatformInitSettings(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6003D4E")]
	[Address(RVA = "0xB39810", Offset = "0xB39810", VA = "0xB39810")]
	public AkPlatformInitSettings()
	{
	}

	[Token(Token = "0x6003D4F")]
	[Address(RVA = "0xB39918", Offset = "0xB39918", VA = "0xB39918")]
	internal static IntPtr getCPtr(AkPlatformInitSettings obj)
	{
		return default;
	}

	[Token(Token = "0x6003D50")]
	[Address(RVA = "0xB39968", Offset = "0xB39968", VA = "0xB39968", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6003D51")]
	[Address(RVA = "0xB3999C", Offset = "0xB3999C", VA = "0xB3999C", Slot = "1")]
	~AkPlatformInitSettings()
	{
	}

	[Token(Token = "0x6003D52")]
	[Address(RVA = "0xB39A08", Offset = "0xB39A08", VA = "0xB39A08", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
