using System;
using Il2CppDummyDll;

[Token(Token = "0x20009BE")]
public class AkSerializedCallbackHeader : IDisposable
{
	[Token(Token = "0x40031FF")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003200")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x17000896")]
	public IntPtr pPackage
	{
		[Token(Token = "0x60045B5")]
		[Address(RVA = "0xB4A778", Offset = "0xB4A778", VA = "0xB4A778")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000897")]
	public AkSerializedCallbackHeader pNext
	{
		[Token(Token = "0x60045B6")]
		[Address(RVA = "0xB4A878", Offset = "0xB4A878", VA = "0xB4A878")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000898")]
	public AkCallbackType eType
	{
		[Token(Token = "0x60045B7")]
		[Address(RVA = "0xB4A9C8", Offset = "0xB4A9C8", VA = "0xB4A9C8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60045AF")]
	[Address(RVA = "0xB4A3A4", Offset = "0xB4A3A4", VA = "0xB4A3A4")]
	internal AkSerializedCallbackHeader(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60045B0")]
	[Address(RVA = "0xB4A3E4", Offset = "0xB4A3E4", VA = "0xB4A3E4")]
	public AkSerializedCallbackHeader()
	{
	}

	[Token(Token = "0x60045B1")]
	[Address(RVA = "0xB4A4EC", Offset = "0xB4A4EC", VA = "0xB4A4EC")]
	internal static IntPtr getCPtr(AkSerializedCallbackHeader obj)
	{
		return default;
	}

	[Token(Token = "0x60045B2")]
	[Address(RVA = "0xB4A53C", Offset = "0xB4A53C", VA = "0xB4A53C", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60045B3")]
	[Address(RVA = "0xB4A570", Offset = "0xB4A570", VA = "0xB4A570", Slot = "1")]
	~AkSerializedCallbackHeader()
	{
	}

	[Token(Token = "0x60045B4")]
	[Address(RVA = "0xB4A5DC", Offset = "0xB4A5DC", VA = "0xB4A5DC", Slot = "6")]
	public virtual void Dispose()
	{
	}

	[Token(Token = "0x60045B8")]
	[Address(RVA = "0xB4AAC8", Offset = "0xB4AAC8", VA = "0xB4AAC8")]
	public IntPtr GetData()
	{
		return default;
	}
}
