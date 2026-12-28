using System;
using Il2CppDummyDll;

[Token(Token = "0x20009B1")]
public class AkPlaylistArray : IDisposable
{
	[Token(Token = "0x4003183")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003184")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x6004502")]
	[Address(RVA = "0xB3B134", Offset = "0xB3B134", VA = "0xB3B134")]
	internal AkPlaylistArray(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6004503")]
	[Address(RVA = "0xB3BD90", Offset = "0xB3BD90", VA = "0xB3BD90")]
	public AkPlaylistArray()
	{
	}

	[Token(Token = "0x6004504")]
	[Address(RVA = "0xB3BE98", Offset = "0xB3BE98", VA = "0xB3BE98")]
	internal static IntPtr getCPtr(AkPlaylistArray obj)
	{
		return default;
	}

	[Token(Token = "0x6004505")]
	[Address(RVA = "0xB3B34C", Offset = "0xB3B34C", VA = "0xB3B34C", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6004506")]
	[Address(RVA = "0xB3B3E4", Offset = "0xB3B3E4", VA = "0xB3B3E4", Slot = "1")]
	~AkPlaylistArray()
	{
	}

	[Token(Token = "0x6004507")]
	[Address(RVA = "0xB3B5F4", Offset = "0xB3B5F4", VA = "0xB3B5F4", Slot = "6")]
	public virtual void Dispose()
	{
	}

	[Token(Token = "0x6004508")]
	[Address(RVA = "0xB3BF80", Offset = "0xB3BF80", VA = "0xB3BF80")]
	public AkIterator Begin()
	{
		return null;
	}

	[Token(Token = "0x6004509")]
	[Address(RVA = "0xB3C0B4", Offset = "0xB3C0B4", VA = "0xB3C0B4")]
	public AkIterator End()
	{
		return null;
	}

	[Token(Token = "0x600450A")]
	[Address(RVA = "0xB3C1E8", Offset = "0xB3C1E8", VA = "0xB3C1E8")]
	public AkIterator FindEx(AkPlaylistItem in_Item)
	{
		return null;
	}

	[Token(Token = "0x600450B")]
	[Address(RVA = "0xB3C3C0", Offset = "0xB3C3C0", VA = "0xB3C3C0")]
	public AkIterator Erase(AkIterator in_rIter)
	{
		return null;
	}

	[Token(Token = "0x600450C")]
	[Address(RVA = "0xB3C52C", Offset = "0xB3C52C", VA = "0xB3C52C")]
	public void Erase(uint in_uIndex)
	{
	}

	[Token(Token = "0x600450D")]
	[Address(RVA = "0xB3C64C", Offset = "0xB3C64C", VA = "0xB3C64C")]
	public AkIterator EraseSwap(AkIterator in_rIter)
	{
		return null;
	}

	[Token(Token = "0x600450E")]
	[Address(RVA = "0xB3C7B8", Offset = "0xB3C7B8", VA = "0xB3C7B8")]
	public AKRESULT Reserve(uint in_ulReserve)
	{
		return default;
	}

	[Token(Token = "0x600450F")]
	[Address(RVA = "0xB3C8D8", Offset = "0xB3C8D8", VA = "0xB3C8D8")]
	public uint Reserved()
	{
		return default;
	}

	[Token(Token = "0x6004510")]
	[Address(RVA = "0xB3C9D8", Offset = "0xB3C9D8", VA = "0xB3C9D8")]
	public void Term()
	{
	}

	[Token(Token = "0x6004511")]
	[Address(RVA = "0xB3CAD8", Offset = "0xB3CAD8", VA = "0xB3CAD8")]
	public uint Length()
	{
		return default;
	}

	[Token(Token = "0x6004512")]
	[Address(RVA = "0xB3CBD8", Offset = "0xB3CBD8", VA = "0xB3CBD8")]
	public bool IsEmpty()
	{
		return default;
	}

	[Token(Token = "0x6004513")]
	[Address(RVA = "0xB3CCE0", Offset = "0xB3CCE0", VA = "0xB3CCE0")]
	public AkPlaylistItem Exists(AkPlaylistItem in_Item)
	{
		return null;
	}

	[Token(Token = "0x6004514")]
	[Address(RVA = "0xB3CEC4", Offset = "0xB3CEC4", VA = "0xB3CEC4")]
	public AkPlaylistItem AddLast()
	{
		return null;
	}

	[Token(Token = "0x6004515")]
	[Address(RVA = "0xB3D014", Offset = "0xB3D014", VA = "0xB3D014")]
	public AkPlaylistItem AddLast(AkPlaylistItem in_rItem)
	{
		return null;
	}

	[Token(Token = "0x6004516")]
	[Address(RVA = "0xB3D1B8", Offset = "0xB3D1B8", VA = "0xB3D1B8")]
	public AkPlaylistItem Last()
	{
		return null;
	}

	[Token(Token = "0x6004517")]
	[Address(RVA = "0xB3D2EC", Offset = "0xB3D2EC", VA = "0xB3D2EC")]
	public void RemoveLast()
	{
	}

	[Token(Token = "0x6004518")]
	[Address(RVA = "0xB3D3EC", Offset = "0xB3D3EC", VA = "0xB3D3EC")]
	public AKRESULT Remove(AkPlaylistItem in_rItem)
	{
		return default;
	}

	[Token(Token = "0x6004519")]
	[Address(RVA = "0xB3D540", Offset = "0xB3D540", VA = "0xB3D540")]
	public AKRESULT RemoveSwap(AkPlaylistItem in_rItem)
	{
		return default;
	}

	[Token(Token = "0x600451A")]
	[Address(RVA = "0xB3D694", Offset = "0xB3D694", VA = "0xB3D694")]
	public void RemoveAll()
	{
	}

	[Token(Token = "0x600451B")]
	[Address(RVA = "0xB3D794", Offset = "0xB3D794", VA = "0xB3D794")]
	public AkPlaylistItem ItemAtIndex(uint uiIndex)
	{
		return null;
	}

	[Token(Token = "0x600451C")]
	[Address(RVA = "0xB3D8E8", Offset = "0xB3D8E8", VA = "0xB3D8E8")]
	public AkPlaylistItem Insert(uint in_uIndex)
	{
		return null;
	}

	[Token(Token = "0x600451D")]
	[Address(RVA = "0xB3DA58", Offset = "0xB3DA58", VA = "0xB3DA58")]
	public bool GrowArray(uint in_uGrowBy)
	{
		return default;
	}

	[Token(Token = "0x600451E")]
	[Address(RVA = "0xB3DB80", Offset = "0xB3DB80", VA = "0xB3DB80")]
	public bool GrowArray()
	{
		return default;
	}

	[Token(Token = "0x600451F")]
	[Address(RVA = "0xB3DC88", Offset = "0xB3DC88", VA = "0xB3DC88")]
	public bool Resize(uint in_uiSize)
	{
		return default;
	}

	[Token(Token = "0x6004520")]
	[Address(RVA = "0xB3DDB0", Offset = "0xB3DDB0", VA = "0xB3DDB0")]
	public void Transfer(AkPlaylistArray in_rSource)
	{
	}

	[Token(Token = "0x6004521")]
	[Address(RVA = "0xB3DF04", Offset = "0xB3DF04", VA = "0xB3DF04")]
	public AKRESULT Copy(AkPlaylistArray in_rSource)
	{
		return default;
	}
}
