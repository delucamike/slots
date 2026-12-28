using System;
using Il2CppDummyDll;

[Token(Token = "0x20009B2")]
public class AkPlaylistItem : IDisposable
{
	[Token(Token = "0x4003185")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003186")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x17000868")]
	public uint audioNodeID
	{
		[Token(Token = "0x600452D")]
		[Address(RVA = "0xB3EA44", Offset = "0xB3EA44", VA = "0xB3EA44")]
		get
		{
			return default;
		}
		[Token(Token = "0x600452C")]
		[Address(RVA = "0xB3E924", Offset = "0xB3E924", VA = "0xB3E924")]
		set
		{
		}
	}

	[Token(Token = "0x17000869")]
	public int msDelay
	{
		[Token(Token = "0x600452F")]
		[Address(RVA = "0xB3EC64", Offset = "0xB3EC64", VA = "0xB3EC64")]
		get
		{
			return default;
		}
		[Token(Token = "0x600452E")]
		[Address(RVA = "0xB3EB44", Offset = "0xB3EB44", VA = "0xB3EB44")]
		set
		{
		}
	}

	[Token(Token = "0x1700086A")]
	public IntPtr pCustomInfo
	{
		[Token(Token = "0x6004531")]
		[Address(RVA = "0xB3EE84", Offset = "0xB3EE84", VA = "0xB3EE84")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004530")]
		[Address(RVA = "0xB3ED64", Offset = "0xB3ED64", VA = "0xB3ED64")]
		set
		{
		}
	}

	[Token(Token = "0x6004522")]
	[Address(RVA = "0xB3CE84", Offset = "0xB3CE84", VA = "0xB3CE84")]
	internal AkPlaylistItem(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6004523")]
	[Address(RVA = "0xB3E058", Offset = "0xB3E058", VA = "0xB3E058")]
	public AkPlaylistItem()
	{
	}

	[Token(Token = "0x6004524")]
	[Address(RVA = "0xB3E160", Offset = "0xB3E160", VA = "0xB3E160")]
	public AkPlaylistItem(AkPlaylistItem in_rCopy)
	{
	}

	[Token(Token = "0x6004525")]
	[Address(RVA = "0xB3C2C8", Offset = "0xB3C2C8", VA = "0xB3C2C8")]
	internal static IntPtr getCPtr(AkPlaylistItem obj)
	{
		return default;
	}

	[Token(Token = "0x6004526")]
	[Address(RVA = "0xB3E2BC", Offset = "0xB3E2BC", VA = "0xB3E2BC", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6004527")]
	[Address(RVA = "0xB3E2F0", Offset = "0xB3E2F0", VA = "0xB3E2F0", Slot = "1")]
	~AkPlaylistItem()
	{
	}

	[Token(Token = "0x6004528")]
	[Address(RVA = "0xB3E35C", Offset = "0xB3E35C", VA = "0xB3E35C", Slot = "6")]
	public virtual void Dispose()
	{
	}

	[Token(Token = "0x6004529")]
	[Address(RVA = "0xB3E4F8", Offset = "0xB3E4F8", VA = "0xB3E4F8")]
	public AkPlaylistItem Assign(AkPlaylistItem in_rCopy)
	{
		return null;
	}

	[Token(Token = "0x600452A")]
	[Address(RVA = "0xB3E680", Offset = "0xB3E680", VA = "0xB3E680")]
	public bool IsEqualTo(AkPlaylistItem in_rCopy)
	{
		return default;
	}

	[Token(Token = "0x600452B")]
	[Address(RVA = "0xB3E7DC", Offset = "0xB3E7DC", VA = "0xB3E7DC")]
	public AKRESULT SetExternalSources(uint in_nExternalSrc, AkExternalSourceInfo in_pExternalSrc)
	{
		return default;
	}
}
