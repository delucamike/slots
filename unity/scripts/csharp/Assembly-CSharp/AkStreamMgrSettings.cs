using System;
using Il2CppDummyDll;

[Token(Token = "0x20009C5")]
public class AkStreamMgrSettings : IDisposable
{
	[Token(Token = "0x400320E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x400320F")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x170008A9")]
	public uint uMemorySize
	{
		[Token(Token = "0x6004601")]
		[Address(RVA = "0x18C4AF8", Offset = "0x18C4AF8", VA = "0x18C4AF8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004600")]
		[Address(RVA = "0x18C4A78", Offset = "0x18C4A78", VA = "0x18C4A78")]
		set
		{
		}
	}

	[Token(Token = "0x60045FA")]
	[Address(RVA = "0x18C47B4", Offset = "0x18C47B4", VA = "0x18C47B4")]
	internal AkStreamMgrSettings(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60045FB")]
	[Address(RVA = "0x18C47F4", Offset = "0x18C47F4", VA = "0x18C47F4")]
	public AkStreamMgrSettings()
	{
	}

	[Token(Token = "0x60045FC")]
	[Address(RVA = "0x18C487C", Offset = "0x18C487C", VA = "0x18C487C")]
	internal static IntPtr getCPtr(AkStreamMgrSettings obj)
	{
		return default;
	}

	[Token(Token = "0x60045FD")]
	[Address(RVA = "0x18C48CC", Offset = "0x18C48CC", VA = "0x18C48CC", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60045FE")]
	[Address(RVA = "0x18C4900", Offset = "0x18C4900", VA = "0x18C4900", Slot = "1")]
	~AkStreamMgrSettings()
	{
	}

	[Token(Token = "0x60045FF")]
	[Address(RVA = "0x18C496C", Offset = "0x18C496C", VA = "0x18C496C", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
