using System;
using Il2CppDummyDll;

[Token(Token = "0x2000983")]
public class AkChannelEmitter : IDisposable
{
	[Token(Token = "0x400304C")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x400304D")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x170007DD")]
	public AkTransform position
	{
		[Token(Token = "0x6004351")]
		[Address(RVA = "0x1986E94", Offset = "0x1986E94", VA = "0x1986E94")]
		get
		{
			return null;
		}
		[Token(Token = "0x6004350")]
		[Address(RVA = "0x1986DFC", Offset = "0x1986DFC", VA = "0x1986DFC")]
		set
		{
		}
	}

	[Token(Token = "0x170007DE")]
	public uint uInputChannels
	{
		[Token(Token = "0x6004353")]
		[Address(RVA = "0x1986FD4", Offset = "0x1986FD4", VA = "0x1986FD4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004352")]
		[Address(RVA = "0x1986F54", Offset = "0x1986F54", VA = "0x1986F54")]
		set
		{
		}
	}

	[Token(Token = "0x600434A")]
	[Address(RVA = "0x1986B38", Offset = "0x1986B38", VA = "0x1986B38")]
	internal AkChannelEmitter(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x600434B")]
	[Address(RVA = "0x1986B78", Offset = "0x1986B78", VA = "0x1986B78")]
	public AkChannelEmitter()
	{
	}

	[Token(Token = "0x600434C")]
	[Address(RVA = "0x1986C00", Offset = "0x1986C00", VA = "0x1986C00")]
	internal static IntPtr getCPtr(AkChannelEmitter obj)
	{
		return default;
	}

	[Token(Token = "0x600434D")]
	[Address(RVA = "0x1986C50", Offset = "0x1986C50", VA = "0x1986C50", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x600434E")]
	[Address(RVA = "0x1986C84", Offset = "0x1986C84", VA = "0x1986C84", Slot = "1")]
	~AkChannelEmitter()
	{
	}

	[Token(Token = "0x600434F")]
	[Address(RVA = "0x1986CF0", Offset = "0x1986CF0", VA = "0x1986CF0", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
