using System;
using Il2CppDummyDll;

[Token(Token = "0x200098E")]
public class AkExternalSourceInfo : IDisposable
{
	[Token(Token = "0x4003070")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003071")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x170007FB")]
	public uint iExternalSrcCookie
	{
		[Token(Token = "0x60043AA")]
		[Address(RVA = "0x198D7D4", Offset = "0x198D7D4", VA = "0x198D7D4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60043A9")]
		[Address(RVA = "0x198D754", Offset = "0x198D754", VA = "0x198D754")]
		set
		{
		}
	}

	[Token(Token = "0x170007FC")]
	public uint idCodec
	{
		[Token(Token = "0x60043AC")]
		[Address(RVA = "0x198D8C4", Offset = "0x198D8C4", VA = "0x198D8C4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60043AB")]
		[Address(RVA = "0x198D844", Offset = "0x198D844", VA = "0x198D844")]
		set
		{
		}
	}

	[Token(Token = "0x170007FD")]
	public string szFile
	{
		[Token(Token = "0x60043AE")]
		[Address(RVA = "0x198D9B4", Offset = "0x198D9B4", VA = "0x198D9B4")]
		get
		{
			return null;
		}
		[Token(Token = "0x60043AD")]
		[Address(RVA = "0x198D934", Offset = "0x198D934", VA = "0x198D934")]
		set
		{
		}
	}

	[Token(Token = "0x170007FE")]
	public IntPtr pInMemory
	{
		[Token(Token = "0x60043B0")]
		[Address(RVA = "0x198DADC", Offset = "0x198DADC", VA = "0x198DADC")]
		get
		{
			return default;
		}
		[Token(Token = "0x60043AF")]
		[Address(RVA = "0x198DA5C", Offset = "0x198DA5C", VA = "0x198DA5C")]
		set
		{
		}
	}

	[Token(Token = "0x170007FF")]
	public uint uiMemorySize
	{
		[Token(Token = "0x60043B2")]
		[Address(RVA = "0x198DBCC", Offset = "0x198DBCC", VA = "0x198DBCC")]
		get
		{
			return default;
		}
		[Token(Token = "0x60043B1")]
		[Address(RVA = "0x198DB4C", Offset = "0x198DB4C", VA = "0x198DB4C")]
		set
		{
		}
	}

	[Token(Token = "0x17000800")]
	public uint idFile
	{
		[Token(Token = "0x60043B4")]
		[Address(RVA = "0x198DCBC", Offset = "0x198DCBC", VA = "0x198DCBC")]
		get
		{
			return default;
		}
		[Token(Token = "0x60043B3")]
		[Address(RVA = "0x198DC3C", Offset = "0x198DC3C", VA = "0x198DC3C")]
		set
		{
		}
	}

	[Token(Token = "0x60043A0")]
	[Address(RVA = "0x198D278", Offset = "0x198D278", VA = "0x198D278")]
	internal AkExternalSourceInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60043A1")]
	[Address(RVA = "0x198D2B8", Offset = "0x198D2B8", VA = "0x198D2B8")]
	public AkExternalSourceInfo()
	{
	}

	[Token(Token = "0x60043A2")]
	[Address(RVA = "0x198D340", Offset = "0x198D340", VA = "0x198D340")]
	public AkExternalSourceInfo(IntPtr in_pInMemory, uint in_uiMemorySize, uint in_iExternalSrcCookie, uint in_idCodec)
	{
	}

	[Token(Token = "0x60043A3")]
	[Address(RVA = "0x198D3F8", Offset = "0x198D3F8", VA = "0x198D3F8")]
	public AkExternalSourceInfo(string in_pszFileName, uint in_iExternalSrcCookie, uint in_idCodec)
	{
	}

	[Token(Token = "0x60043A4")]
	[Address(RVA = "0x198D4A8", Offset = "0x198D4A8", VA = "0x198D4A8")]
	public AkExternalSourceInfo(uint in_idFile, uint in_iExternalSrcCookie, uint in_idCodec)
	{
	}

	[Token(Token = "0x60043A5")]
	[Address(RVA = "0x198D558", Offset = "0x198D558", VA = "0x198D558")]
	internal static IntPtr getCPtr(AkExternalSourceInfo obj)
	{
		return default;
	}

	[Token(Token = "0x60043A6")]
	[Address(RVA = "0x198D5A8", Offset = "0x198D5A8", VA = "0x198D5A8", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60043A7")]
	[Address(RVA = "0x198D5DC", Offset = "0x198D5DC", VA = "0x198D5DC", Slot = "1")]
	~AkExternalSourceInfo()
	{
	}

	[Token(Token = "0x60043A8")]
	[Address(RVA = "0x198D648", Offset = "0x198D648", VA = "0x198D648", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
