using System;
using Il2CppDummyDll;

[Token(Token = "0x2000994")]
public class AkIterator : IDisposable
{
	[Token(Token = "0x4003086")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003087")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x17000815")]
	public AkPlaylistItem pItem
	{
		[Token(Token = "0x60043FA")]
		[Address(RVA = "0x1992404", Offset = "0x1992404", VA = "0x1992404")]
		get
		{
			return null;
		}
		[Token(Token = "0x60043F9")]
		[Address(RVA = "0x199236C", Offset = "0x199236C", VA = "0x199236C")]
		set
		{
		}
	}

	[Token(Token = "0x60043F3")]
	[Address(RVA = "0x19920A8", Offset = "0x19920A8", VA = "0x19920A8")]
	internal AkIterator(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60043F4")]
	[Address(RVA = "0x19920E8", Offset = "0x19920E8", VA = "0x19920E8")]
	public AkIterator()
	{
	}

	[Token(Token = "0x60043F5")]
	[Address(RVA = "0x1992170", Offset = "0x1992170", VA = "0x1992170")]
	internal static IntPtr getCPtr(AkIterator obj)
	{
		return default;
	}

	[Token(Token = "0x60043F6")]
	[Address(RVA = "0x19921C0", Offset = "0x19921C0", VA = "0x19921C0", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60043F7")]
	[Address(RVA = "0x19921F4", Offset = "0x19921F4", VA = "0x19921F4", Slot = "1")]
	~AkIterator()
	{
	}

	[Token(Token = "0x60043F8")]
	[Address(RVA = "0x1992260", Offset = "0x1992260", VA = "0x1992260", Slot = "6")]
	public virtual void Dispose()
	{
	}

	[Token(Token = "0x60043FB")]
	[Address(RVA = "0x19924C4", Offset = "0x19924C4", VA = "0x19924C4")]
	public AkIterator NextIter()
	{
		return null;
	}

	[Token(Token = "0x60043FC")]
	[Address(RVA = "0x1992568", Offset = "0x1992568", VA = "0x1992568")]
	public AkIterator PrevIter()
	{
		return null;
	}

	[Token(Token = "0x60043FD")]
	[Address(RVA = "0x199260C", Offset = "0x199260C", VA = "0x199260C")]
	public AkPlaylistItem GetItem()
	{
		return null;
	}

	[Token(Token = "0x60043FE")]
	[Address(RVA = "0x19926B0", Offset = "0x19926B0", VA = "0x19926B0")]
	public bool IsEqualTo(AkIterator in_rOp)
	{
		return default;
	}

	[Token(Token = "0x60043FF")]
	[Address(RVA = "0x1992764", Offset = "0x1992764", VA = "0x1992764")]
	public bool IsDifferentFrom(AkIterator in_rOp)
	{
		return default;
	}
}
