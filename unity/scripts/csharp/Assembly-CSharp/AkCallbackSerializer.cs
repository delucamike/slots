using System;
using Il2CppDummyDll;

[Token(Token = "0x200097F")]
public class AkCallbackSerializer : IDisposable
{
	[Token(Token = "0x400302A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x400302B")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x6004326")]
	[Address(RVA = "0x1985C8C", Offset = "0x1985C8C", VA = "0x1985C8C")]
	internal AkCallbackSerializer(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6004327")]
	[Address(RVA = "0x1985CCC", Offset = "0x1985CCC", VA = "0x1985CCC")]
	public AkCallbackSerializer()
	{
	}

	[Token(Token = "0x6004328")]
	[Address(RVA = "0x1985D54", Offset = "0x1985D54", VA = "0x1985D54")]
	internal static IntPtr getCPtr(AkCallbackSerializer obj)
	{
		return default;
	}

	[Token(Token = "0x6004329")]
	[Address(RVA = "0x1985DA4", Offset = "0x1985DA4", VA = "0x1985DA4", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x600432A")]
	[Address(RVA = "0x1985DD8", Offset = "0x1985DD8", VA = "0x1985DD8", Slot = "1")]
	~AkCallbackSerializer()
	{
	}

	[Token(Token = "0x600432B")]
	[Address(RVA = "0x1985E44", Offset = "0x1985E44", VA = "0x1985E44", Slot = "6")]
	public virtual void Dispose()
	{
	}

	[Token(Token = "0x600432C")]
	[Address(RVA = "0x1983710", Offset = "0x1983710", VA = "0x1983710")]
	public static AKRESULT Init(IntPtr in_pMemory, uint in_uSize)
	{
		return default;
	}

	[Token(Token = "0x600432D")]
	[Address(RVA = "0x198386C", Offset = "0x198386C", VA = "0x198386C")]
	public static void Term()
	{
	}

	[Token(Token = "0x600432E")]
	[Address(RVA = "0x19846A8", Offset = "0x19846A8", VA = "0x19846A8")]
	public static IntPtr Lock()
	{
		return default;
	}

	[Token(Token = "0x600432F")]
	[Address(RVA = "0x1983954", Offset = "0x1983954", VA = "0x1983954")]
	public static void SetLocalOutput(uint in_uErrorLevel)
	{
	}

	[Token(Token = "0x6004330")]
	[Address(RVA = "0x1984FBC", Offset = "0x1984FBC", VA = "0x1984FBC")]
	public static void Unlock()
	{
	}

	[Token(Token = "0x6004331")]
	[Address(RVA = "0x1985F50", Offset = "0x1985F50", VA = "0x1985F50")]
	public static AKRESULT AudioSourceChangeCallbackFunc(bool in_bOtherAudioPlaying, object in_pCookie)
	{
		return default;
	}
}
