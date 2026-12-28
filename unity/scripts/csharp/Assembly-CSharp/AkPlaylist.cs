using System;
using Il2CppDummyDll;

[Token(Token = "0x20009B0")]
public class AkPlaylist : AkPlaylistArray
{
	[Token(Token = "0x4003182")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr swigCPtr;

	[Token(Token = "0x60044F7")]
	[Address(RVA = "0xB3B004", Offset = "0xB3B004", VA = "0xB3B004")]
	internal AkPlaylist(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60044F8")]
	[Address(RVA = "0xB3B174", Offset = "0xB3B174", VA = "0xB3B174")]
	public AkPlaylist()
	{
	}

	[Token(Token = "0x60044F9")]
	[Address(RVA = "0xB3B26C", Offset = "0xB3B26C", VA = "0xB3B26C")]
	internal static IntPtr getCPtr(AkPlaylist obj)
	{
		return default;
	}

	[Token(Token = "0x60044FA")]
	[Address(RVA = "0xB3B2BC", Offset = "0xB3B2BC", VA = "0xB3B2BC", Slot = "5")]
	internal override void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60044FB")]
	[Address(RVA = "0xB3B380", Offset = "0xB3B380", VA = "0xB3B380", Slot = "1")]
	~AkPlaylist()
	{
	}

	[Token(Token = "0x60044FC")]
	[Address(RVA = "0xB3B450", Offset = "0xB3B450", VA = "0xB3B450", Slot = "6")]
	public override void Dispose()
	{
	}

	[Token(Token = "0x60044FD")]
	[Address(RVA = "0xB3B6F8", Offset = "0xB3B6F8", VA = "0xB3B6F8")]
	public AKRESULT Enqueue(uint in_audioNodeID, int in_msDelay, IntPtr in_pCustomInfo, uint in_cExternals, AkExternalSourceInfo in_pExternalSources)
	{
		return default;
	}

	[Token(Token = "0x60044FE")]
	[Address(RVA = "0xB3B890", Offset = "0xB3B890", VA = "0xB3B890")]
	public AKRESULT Enqueue(uint in_audioNodeID, int in_msDelay, IntPtr in_pCustomInfo, uint in_cExternals)
	{
		return default;
	}

	[Token(Token = "0x60044FF")]
	[Address(RVA = "0xB3B9F0", Offset = "0xB3B9F0", VA = "0xB3B9F0")]
	public AKRESULT Enqueue(uint in_audioNodeID, int in_msDelay, IntPtr in_pCustomInfo)
	{
		return default;
	}

	[Token(Token = "0x6004500")]
	[Address(RVA = "0xB3BB40", Offset = "0xB3BB40", VA = "0xB3BB40")]
	public AKRESULT Enqueue(uint in_audioNodeID, int in_msDelay)
	{
		return default;
	}

	[Token(Token = "0x6004501")]
	[Address(RVA = "0xB3BC70", Offset = "0xB3BC70", VA = "0xB3BC70")]
	public AKRESULT Enqueue(uint in_audioNodeID)
	{
		return default;
	}
}
