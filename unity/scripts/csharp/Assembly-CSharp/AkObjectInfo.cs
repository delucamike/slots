using System;
using Il2CppDummyDll;

[Token(Token = "0x20009AB")]
public class AkObjectInfo : IDisposable
{
	[Token(Token = "0x4003176")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003177")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x1700085F")]
	public uint objID
	{
		[Token(Token = "0x60044D6")]
		[Address(RVA = "0xB36B5C", Offset = "0xB36B5C", VA = "0xB36B5C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60044D5")]
		[Address(RVA = "0xB36A3C", Offset = "0xB36A3C", VA = "0xB36A3C")]
		set
		{
		}
	}

	[Token(Token = "0x17000860")]
	public uint parentID
	{
		[Token(Token = "0x60044D8")]
		[Address(RVA = "0xB36D7C", Offset = "0xB36D7C", VA = "0xB36D7C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60044D7")]
		[Address(RVA = "0xB36C5C", Offset = "0xB36C5C", VA = "0xB36C5C")]
		set
		{
		}
	}

	[Token(Token = "0x17000861")]
	public int iDepth
	{
		[Token(Token = "0x60044DA")]
		[Address(RVA = "0xB36F9C", Offset = "0xB36F9C", VA = "0xB36F9C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60044D9")]
		[Address(RVA = "0xB36E7C", Offset = "0xB36E7C", VA = "0xB36E7C")]
		set
		{
		}
	}

	[Token(Token = "0x60044CF")]
	[Address(RVA = "0xB36668", Offset = "0xB36668", VA = "0xB36668")]
	internal AkObjectInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60044D0")]
	[Address(RVA = "0xB366A8", Offset = "0xB366A8", VA = "0xB366A8")]
	public AkObjectInfo()
	{
	}

	[Token(Token = "0x60044D1")]
	[Address(RVA = "0xB367B0", Offset = "0xB367B0", VA = "0xB367B0")]
	internal static IntPtr getCPtr(AkObjectInfo obj)
	{
		return default;
	}

	[Token(Token = "0x60044D2")]
	[Address(RVA = "0xB36800", Offset = "0xB36800", VA = "0xB36800", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60044D3")]
	[Address(RVA = "0xB36834", Offset = "0xB36834", VA = "0xB36834", Slot = "1")]
	~AkObjectInfo()
	{
	}

	[Token(Token = "0x60044D4")]
	[Address(RVA = "0xB368A0", Offset = "0xB368A0", VA = "0xB368A0", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
