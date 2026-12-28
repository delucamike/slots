using System;
using Il2CppDummyDll;

[Token(Token = "0x20009C3")]
public class AkSourceSettings : IDisposable
{
	[Token(Token = "0x400320A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x400320B")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x170008A0")]
	public uint sourceID
	{
		[Token(Token = "0x60045E3")]
		[Address(RVA = "0x18C2D98", Offset = "0x18C2D98", VA = "0x18C2D98")]
		get
		{
			return default;
		}
		[Token(Token = "0x60045E2")]
		[Address(RVA = "0x18C2D18", Offset = "0x18C2D18", VA = "0x18C2D18")]
		set
		{
		}
	}

	[Token(Token = "0x170008A1")]
	public IntPtr pMediaMemory
	{
		[Token(Token = "0x60045E5")]
		[Address(RVA = "0x18C2E88", Offset = "0x18C2E88", VA = "0x18C2E88")]
		get
		{
			return default;
		}
		[Token(Token = "0x60045E4")]
		[Address(RVA = "0x18C2E08", Offset = "0x18C2E08", VA = "0x18C2E08")]
		set
		{
		}
	}

	[Token(Token = "0x170008A2")]
	public uint uMediaSize
	{
		[Token(Token = "0x60045E7")]
		[Address(RVA = "0x18C2F78", Offset = "0x18C2F78", VA = "0x18C2F78")]
		get
		{
			return default;
		}
		[Token(Token = "0x60045E6")]
		[Address(RVA = "0x18C2EF8", Offset = "0x18C2EF8", VA = "0x18C2EF8")]
		set
		{
		}
	}

	[Token(Token = "0x60045DC")]
	[Address(RVA = "0x18C2A54", Offset = "0x18C2A54", VA = "0x18C2A54")]
	internal AkSourceSettings(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60045DD")]
	[Address(RVA = "0x18C2A94", Offset = "0x18C2A94", VA = "0x18C2A94")]
	public AkSourceSettings()
	{
	}

	[Token(Token = "0x60045DE")]
	[Address(RVA = "0x18C2B1C", Offset = "0x18C2B1C", VA = "0x18C2B1C")]
	internal static IntPtr getCPtr(AkSourceSettings obj)
	{
		return default;
	}

	[Token(Token = "0x60045DF")]
	[Address(RVA = "0x18C2B6C", Offset = "0x18C2B6C", VA = "0x18C2B6C", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60045E0")]
	[Address(RVA = "0x18C2BA0", Offset = "0x18C2BA0", VA = "0x18C2BA0", Slot = "1")]
	~AkSourceSettings()
	{
	}

	[Token(Token = "0x60045E1")]
	[Address(RVA = "0x18C2C0C", Offset = "0x18C2C0C", VA = "0x18C2C0C", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
