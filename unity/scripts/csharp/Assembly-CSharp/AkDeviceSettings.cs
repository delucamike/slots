using System;
using Il2CppDummyDll;

[Token(Token = "0x2000987")]
public class AkDeviceSettings : IDisposable
{
	[Token(Token = "0x4003061")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003062")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x170007DF")]
	public IntPtr pIOMemory
	{
		[Token(Token = "0x600435B")]
		[Address(RVA = "0x19879F8", Offset = "0x19879F8", VA = "0x19879F8")]
		get
		{
			return default;
		}
		[Token(Token = "0x600435A")]
		[Address(RVA = "0x1987978", Offset = "0x1987978", VA = "0x1987978")]
		set
		{
		}
	}

	[Token(Token = "0x170007E0")]
	public uint uIOMemorySize
	{
		[Token(Token = "0x600435D")]
		[Address(RVA = "0x1987AE8", Offset = "0x1987AE8", VA = "0x1987AE8")]
		get
		{
			return default;
		}
		[Token(Token = "0x600435C")]
		[Address(RVA = "0x1987A68", Offset = "0x1987A68", VA = "0x1987A68")]
		set
		{
		}
	}

	[Token(Token = "0x170007E1")]
	public uint uIOMemoryAlignment
	{
		[Token(Token = "0x600435F")]
		[Address(RVA = "0x1987BD8", Offset = "0x1987BD8", VA = "0x1987BD8")]
		get
		{
			return default;
		}
		[Token(Token = "0x600435E")]
		[Address(RVA = "0x1987B58", Offset = "0x1987B58", VA = "0x1987B58")]
		set
		{
		}
	}

	[Token(Token = "0x170007E2")]
	public int ePoolAttributes
	{
		[Token(Token = "0x6004361")]
		[Address(RVA = "0x1987CC8", Offset = "0x1987CC8", VA = "0x1987CC8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004360")]
		[Address(RVA = "0x1987C48", Offset = "0x1987C48", VA = "0x1987C48")]
		set
		{
		}
	}

	[Token(Token = "0x170007E3")]
	public uint uGranularity
	{
		[Token(Token = "0x6004363")]
		[Address(RVA = "0x1987DB8", Offset = "0x1987DB8", VA = "0x1987DB8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004362")]
		[Address(RVA = "0x1987D38", Offset = "0x1987D38", VA = "0x1987D38")]
		set
		{
		}
	}

	[Token(Token = "0x170007E4")]
	public uint uSchedulerTypeFlags
	{
		[Token(Token = "0x6004365")]
		[Address(RVA = "0x1987EA8", Offset = "0x1987EA8", VA = "0x1987EA8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004364")]
		[Address(RVA = "0x1987E28", Offset = "0x1987E28", VA = "0x1987E28")]
		set
		{
		}
	}

	[Token(Token = "0x170007E5")]
	public AkThreadProperties threadProperties
	{
		[Token(Token = "0x6004367")]
		[Address(RVA = "0x1987FB0", Offset = "0x1987FB0", VA = "0x1987FB0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6004366")]
		[Address(RVA = "0x1987F18", Offset = "0x1987F18", VA = "0x1987F18")]
		set
		{
		}
	}

	[Token(Token = "0x170007E6")]
	public float fTargetAutoStmBufferLength
	{
		[Token(Token = "0x6004369")]
		[Address(RVA = "0x19880F0", Offset = "0x19880F0", VA = "0x19880F0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004368")]
		[Address(RVA = "0x1988070", Offset = "0x1988070", VA = "0x1988070")]
		set
		{
		}
	}

	[Token(Token = "0x170007E7")]
	public uint uMaxConcurrentIO
	{
		[Token(Token = "0x600436B")]
		[Address(RVA = "0x19881E0", Offset = "0x19881E0", VA = "0x19881E0")]
		get
		{
			return default;
		}
		[Token(Token = "0x600436A")]
		[Address(RVA = "0x1988160", Offset = "0x1988160", VA = "0x1988160")]
		set
		{
		}
	}

	[Token(Token = "0x170007E8")]
	public bool bUseStreamCache
	{
		[Token(Token = "0x600436D")]
		[Address(RVA = "0x19882D0", Offset = "0x19882D0", VA = "0x19882D0")]
		get
		{
			return default;
		}
		[Token(Token = "0x600436C")]
		[Address(RVA = "0x1988250", Offset = "0x1988250", VA = "0x1988250")]
		set
		{
		}
	}

	[Token(Token = "0x170007E9")]
	public uint uMaxCachePinnedBytes
	{
		[Token(Token = "0x600436F")]
		[Address(RVA = "0x19883C0", Offset = "0x19883C0", VA = "0x19883C0")]
		get
		{
			return default;
		}
		[Token(Token = "0x600436E")]
		[Address(RVA = "0x1988340", Offset = "0x1988340", VA = "0x1988340")]
		set
		{
		}
	}

	[Token(Token = "0x6004354")]
	[Address(RVA = "0x19876B4", Offset = "0x19876B4", VA = "0x19876B4")]
	internal AkDeviceSettings(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6004355")]
	[Address(RVA = "0x19876F4", Offset = "0x19876F4", VA = "0x19876F4")]
	public AkDeviceSettings()
	{
	}

	[Token(Token = "0x6004356")]
	[Address(RVA = "0x198777C", Offset = "0x198777C", VA = "0x198777C")]
	internal static IntPtr getCPtr(AkDeviceSettings obj)
	{
		return default;
	}

	[Token(Token = "0x6004357")]
	[Address(RVA = "0x19877CC", Offset = "0x19877CC", VA = "0x19877CC", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6004358")]
	[Address(RVA = "0x1987800", Offset = "0x1987800", VA = "0x1987800", Slot = "1")]
	~AkDeviceSettings()
	{
	}

	[Token(Token = "0x6004359")]
	[Address(RVA = "0x198786C", Offset = "0x198786C", VA = "0x198786C", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
