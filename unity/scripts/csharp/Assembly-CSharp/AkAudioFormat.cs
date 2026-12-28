using System;
using Il2CppDummyDll;

[Token(Token = "0x2000976")]
public class AkAudioFormat : IDisposable
{
	[Token(Token = "0x4003015")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003016")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x170007C7")]
	public uint uSampleRate
	{
		[Token(Token = "0x60042DA")]
		[Address(RVA = "0x197B790", Offset = "0x197B790", VA = "0x197B790")]
		get
		{
			return default;
		}
		[Token(Token = "0x60042D9")]
		[Address(RVA = "0x197B710", Offset = "0x197B710", VA = "0x197B710")]
		set
		{
		}
	}

	[Token(Token = "0x170007C8")]
	public AkChannelConfig channelConfig
	{
		[Token(Token = "0x60042DC")]
		[Address(RVA = "0x197B904", Offset = "0x197B904", VA = "0x197B904")]
		get
		{
			return null;
		}
		[Token(Token = "0x60042DB")]
		[Address(RVA = "0x197B800", Offset = "0x197B800", VA = "0x197B800")]
		set
		{
		}
	}

	[Token(Token = "0x170007C9")]
	public uint uBitsPerSample
	{
		[Token(Token = "0x60042DE")]
		[Address(RVA = "0x197BA84", Offset = "0x197BA84", VA = "0x197BA84")]
		get
		{
			return default;
		}
		[Token(Token = "0x60042DD")]
		[Address(RVA = "0x197BA04", Offset = "0x197BA04", VA = "0x197BA04")]
		set
		{
		}
	}

	[Token(Token = "0x170007CA")]
	public uint uBlockAlign
	{
		[Token(Token = "0x60042E0")]
		[Address(RVA = "0x197BB74", Offset = "0x197BB74", VA = "0x197BB74")]
		get
		{
			return default;
		}
		[Token(Token = "0x60042DF")]
		[Address(RVA = "0x197BAF4", Offset = "0x197BAF4", VA = "0x197BAF4")]
		set
		{
		}
	}

	[Token(Token = "0x170007CB")]
	public uint uTypeID
	{
		[Token(Token = "0x60042E2")]
		[Address(RVA = "0x197BC64", Offset = "0x197BC64", VA = "0x197BC64")]
		get
		{
			return default;
		}
		[Token(Token = "0x60042E1")]
		[Address(RVA = "0x197BBE4", Offset = "0x197BBE4", VA = "0x197BBE4")]
		set
		{
		}
	}

	[Token(Token = "0x170007CC")]
	public uint uInterleaveID
	{
		[Token(Token = "0x60042E4")]
		[Address(RVA = "0x197BD54", Offset = "0x197BD54", VA = "0x197BD54")]
		get
		{
			return default;
		}
		[Token(Token = "0x60042E3")]
		[Address(RVA = "0x197BCD4", Offset = "0x197BCD4", VA = "0x197BCD4")]
		set
		{
		}
	}

	[Token(Token = "0x60042D3")]
	[Address(RVA = "0x197B44C", Offset = "0x197B44C", VA = "0x197B44C")]
	internal AkAudioFormat(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60042D4")]
	[Address(RVA = "0x197B48C", Offset = "0x197B48C", VA = "0x197B48C")]
	public AkAudioFormat()
	{
	}

	[Token(Token = "0x60042D5")]
	[Address(RVA = "0x197B514", Offset = "0x197B514", VA = "0x197B514")]
	internal static IntPtr getCPtr(AkAudioFormat obj)
	{
		return default;
	}

	[Token(Token = "0x60042D6")]
	[Address(RVA = "0x197B564", Offset = "0x197B564", VA = "0x197B564", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60042D7")]
	[Address(RVA = "0x197B598", Offset = "0x197B598", VA = "0x197B598", Slot = "1")]
	~AkAudioFormat()
	{
	}

	[Token(Token = "0x60042D8")]
	[Address(RVA = "0x197B604", Offset = "0x197B604", VA = "0x197B604", Slot = "6")]
	public virtual void Dispose()
	{
	}

	[Token(Token = "0x60042E5")]
	[Address(RVA = "0x197BDC4", Offset = "0x197BDC4", VA = "0x197BDC4")]
	public uint GetNumChannels()
	{
		return default;
	}

	[Token(Token = "0x60042E6")]
	[Address(RVA = "0x197BE34", Offset = "0x197BE34", VA = "0x197BE34")]
	public uint GetBitsPerSample()
	{
		return default;
	}

	[Token(Token = "0x60042E7")]
	[Address(RVA = "0x197BEA4", Offset = "0x197BEA4", VA = "0x197BEA4")]
	public uint GetBlockAlign()
	{
		return default;
	}

	[Token(Token = "0x60042E8")]
	[Address(RVA = "0x197BF14", Offset = "0x197BF14", VA = "0x197BF14")]
	public uint GetTypeID()
	{
		return default;
	}

	[Token(Token = "0x60042E9")]
	[Address(RVA = "0x197BF84", Offset = "0x197BF84", VA = "0x197BF84")]
	public uint GetInterleaveID()
	{
		return default;
	}

	[Token(Token = "0x60042EA")]
	[Address(RVA = "0x197BFF4", Offset = "0x197BFF4", VA = "0x197BFF4")]
	public void SetAll(uint in_uSampleRate, AkChannelConfig in_channelConfig, uint in_uBitsPerSample, uint in_uBlockAlign, uint in_uTypeID, uint in_uInterleaveID)
	{
	}

	[Token(Token = "0x60042EB")]
	[Address(RVA = "0x197C0EC", Offset = "0x197C0EC", VA = "0x197C0EC")]
	public bool IsChannelConfigSupported()
	{
		return default;
	}
}
