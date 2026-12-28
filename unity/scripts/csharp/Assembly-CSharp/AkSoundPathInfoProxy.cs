using System;
using Il2CppDummyDll;

[Token(Token = "0x20009C0")]
public class AkSoundPathInfoProxy : AkSoundPathInfo
{
	[Token(Token = "0x4003203")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr swigCPtr;

	[Token(Token = "0x60045C7")]
	[Address(RVA = "0x18C1E08", Offset = "0x18C1E08", VA = "0x18C1E08")]
	internal AkSoundPathInfoProxy(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60045C8")]
	[Address(RVA = "0x18C1EB8", Offset = "0x18C1EB8", VA = "0x18C1EB8")]
	public AkSoundPathInfoProxy()
	{
	}

	[Token(Token = "0x60045C9")]
	[Address(RVA = "0x18C1F30", Offset = "0x18C1F30", VA = "0x18C1F30")]
	internal static IntPtr getCPtr(AkSoundPathInfoProxy obj)
	{
		return default;
	}

	[Token(Token = "0x60045CA")]
	[Address(RVA = "0x18C1F80", Offset = "0x18C1F80", VA = "0x18C1F80", Slot = "5")]
	internal override void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60045CB")]
	[Address(RVA = "0x18C2018", Offset = "0x18C2018", VA = "0x18C2018", Slot = "1")]
	~AkSoundPathInfoProxy()
	{
	}

	[Token(Token = "0x60045CC")]
	[Address(RVA = "0x18C207C", Offset = "0x18C207C", VA = "0x18C207C", Slot = "6")]
	public override void Dispose()
	{
	}

	[Token(Token = "0x60045CD")]
	[Address(RVA = "0x18C2190", Offset = "0x18C2190", VA = "0x18C2190")]
	public static int GetSizeOf()
	{
		return default;
	}

	[Token(Token = "0x60045CE")]
	[Address(RVA = "0x18C21F4", Offset = "0x18C21F4", VA = "0x18C21F4")]
	public AkVector GetReflectionPoint(uint idx)
	{
		return null;
	}

	[Token(Token = "0x60045CF")]
	[Address(RVA = "0x18C22C4", Offset = "0x18C22C4", VA = "0x18C22C4")]
	public AkTriangle GetTriangle(uint idx)
	{
		return null;
	}
}
