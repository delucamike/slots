using System;
using Il2CppDummyDll;

[Token(Token = "0x200097E")]
public class AkCallbackInfo : IDisposable
{
	[Token(Token = "0x4003028")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003029")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x170007D8")]
	public IntPtr pCookie
	{
		[Token(Token = "0x6004324")]
		[Address(RVA = "0x1982C74", Offset = "0x1982C74", VA = "0x1982C74")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007D9")]
	public ulong gameObjID
	{
		[Token(Token = "0x6004325")]
		[Address(RVA = "0x1982CE4", Offset = "0x1982CE4", VA = "0x1982CE4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600431E")]
	[Address(RVA = "0x19829B0", Offset = "0x19829B0", VA = "0x19829B0")]
	internal AkCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x600431F")]
	[Address(RVA = "0x19829F0", Offset = "0x19829F0", VA = "0x19829F0")]
	public AkCallbackInfo()
	{
	}

	[Token(Token = "0x6004320")]
	[Address(RVA = "0x1982A78", Offset = "0x1982A78", VA = "0x1982A78")]
	internal static IntPtr getCPtr(AkCallbackInfo obj)
	{
		return default;
	}

	[Token(Token = "0x6004321")]
	[Address(RVA = "0x1982AC8", Offset = "0x1982AC8", VA = "0x1982AC8", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6004322")]
	[Address(RVA = "0x1982AFC", Offset = "0x1982AFC", VA = "0x1982AFC", Slot = "1")]
	~AkCallbackInfo()
	{
	}

	[Token(Token = "0x6004323")]
	[Address(RVA = "0x1982B68", Offset = "0x1982B68", VA = "0x1982B68", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
