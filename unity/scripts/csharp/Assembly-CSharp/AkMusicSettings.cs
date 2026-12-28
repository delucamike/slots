using System;
using Il2CppDummyDll;

[Token(Token = "0x20009A9")]
public class AkMusicSettings : IDisposable
{
	[Token(Token = "0x4003173")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003174")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x17000852")]
	public float fStreamingLookAheadRatio
	{
		[Token(Token = "0x60044BC")]
		[Address(RVA = "0xB353C0", Offset = "0xB353C0", VA = "0xB353C0")]
		get
		{
			return default;
		}
		[Token(Token = "0x60044BB")]
		[Address(RVA = "0xB352A0", Offset = "0xB352A0", VA = "0xB352A0")]
		set
		{
		}
	}

	[Token(Token = "0x60044B5")]
	[Address(RVA = "0xB34ECC", Offset = "0xB34ECC", VA = "0xB34ECC")]
	internal AkMusicSettings(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60044B6")]
	[Address(RVA = "0xB34F0C", Offset = "0xB34F0C", VA = "0xB34F0C")]
	public AkMusicSettings()
	{
	}

	[Token(Token = "0x60044B7")]
	[Address(RVA = "0xB35014", Offset = "0xB35014", VA = "0xB35014")]
	internal static IntPtr getCPtr(AkMusicSettings obj)
	{
		return default;
	}

	[Token(Token = "0x60044B8")]
	[Address(RVA = "0xB35064", Offset = "0xB35064", VA = "0xB35064", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60044B9")]
	[Address(RVA = "0xB35098", Offset = "0xB35098", VA = "0xB35098", Slot = "1")]
	~AkMusicSettings()
	{
	}

	[Token(Token = "0x60044BA")]
	[Address(RVA = "0xB35104", Offset = "0xB35104", VA = "0xB35104", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
