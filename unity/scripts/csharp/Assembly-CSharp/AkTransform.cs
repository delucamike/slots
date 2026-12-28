using System;
using Il2CppDummyDll;

[Token(Token = "0x20009C6")]
public class AkTransform : IDisposable
{
	[Token(Token = "0x4003210")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x4003211")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x6004602")]
	[Address(RVA = "0x18C640C", Offset = "0x18C640C", VA = "0x18C640C")]
	internal AkTransform(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6004603")]
	[Address(RVA = "0x18C644C", Offset = "0x18C644C", VA = "0x18C644C")]
	public AkTransform()
	{
	}

	[Token(Token = "0x6004604")]
	[Address(RVA = "0x18C64D4", Offset = "0x18C64D4", VA = "0x18C64D4")]
	internal static IntPtr getCPtr(AkTransform obj)
	{
		return default;
	}

	[Token(Token = "0x6004605")]
	[Address(RVA = "0x18C6524", Offset = "0x18C6524", VA = "0x18C6524", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6004606")]
	[Address(RVA = "0x18C6558", Offset = "0x18C6558", VA = "0x18C6558", Slot = "1")]
	~AkTransform()
	{
	}

	[Token(Token = "0x6004607")]
	[Address(RVA = "0x18C65C4", Offset = "0x18C65C4", VA = "0x18C65C4", Slot = "6")]
	public virtual void Dispose()
	{
	}

	[Token(Token = "0x6004608")]
	[Address(RVA = "0x18C66D0", Offset = "0x18C66D0", VA = "0x18C66D0")]
	public AkVector Position()
	{
		return null;
	}

	[Token(Token = "0x6004609")]
	[Address(RVA = "0x18C6774", Offset = "0x18C6774", VA = "0x18C6774")]
	public AkVector OrientationFront()
	{
		return null;
	}

	[Token(Token = "0x600460A")]
	[Address(RVA = "0x18C6818", Offset = "0x18C6818", VA = "0x18C6818")]
	public AkVector OrientationTop()
	{
		return null;
	}

	[Token(Token = "0x600460B")]
	[Address(RVA = "0x18C68BC", Offset = "0x18C68BC", VA = "0x18C68BC")]
	public void Set(AkVector in_position, AkVector in_orientationFront, AkVector in_orientationTop)
	{
	}

	[Token(Token = "0x600460C")]
	[Address(RVA = "0x18C69A8", Offset = "0x18C69A8", VA = "0x18C69A8")]
	public void Set(float in_positionX, float in_positionY, float in_positionZ, float in_orientFrontX, float in_orientFrontY, float in_orientFrontZ, float in_orientTopX, float in_orientTopY, float in_orientTopZ)
	{
	}

	[Token(Token = "0x600460D")]
	[Address(RVA = "0x18C6AC8", Offset = "0x18C6AC8", VA = "0x18C6AC8")]
	public void SetPosition(AkVector in_position)
	{
	}

	[Token(Token = "0x600460E")]
	[Address(RVA = "0x18C6B7C", Offset = "0x18C6B7C", VA = "0x18C6B7C")]
	public void SetPosition(float in_x, float in_y, float in_z)
	{
	}

	[Token(Token = "0x600460F")]
	[Address(RVA = "0x18C6C14", Offset = "0x18C6C14", VA = "0x18C6C14")]
	public void SetOrientation(AkVector in_orientationFront, AkVector in_orientationTop)
	{
	}

	[Token(Token = "0x6004610")]
	[Address(RVA = "0x18C6CE0", Offset = "0x18C6CE0", VA = "0x18C6CE0")]
	public void SetOrientation(float in_orientFrontX, float in_orientFrontY, float in_orientFrontZ, float in_orientTopX, float in_orientTopY, float in_orientTopZ)
	{
	}
}
