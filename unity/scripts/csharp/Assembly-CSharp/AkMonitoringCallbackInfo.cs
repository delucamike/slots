using System;
using Il2CppDummyDll;

[Token(Token = "0x20009A6")]
public class AkMonitoringCallbackInfo : IDisposable
{
	[Token(Token = "0x400316C")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x400316D")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x17000849")]
	public AkMonitorErrorCode errorCode
	{
		[Token(Token = "0x60044A6")]
		[Address(RVA = "0xB33FA8", Offset = "0xB33FA8", VA = "0xB33FA8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700084A")]
	public AkMonitorErrorLevel errorLevel
	{
		[Token(Token = "0x60044A7")]
		[Address(RVA = "0xB340A8", Offset = "0xB340A8", VA = "0xB340A8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700084B")]
	public uint playingID
	{
		[Token(Token = "0x60044A8")]
		[Address(RVA = "0xB341A8", Offset = "0xB341A8", VA = "0xB341A8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700084C")]
	public ulong gameObjID
	{
		[Token(Token = "0x60044A9")]
		[Address(RVA = "0xB342A8", Offset = "0xB342A8", VA = "0xB342A8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700084D")]
	public string message
	{
		[Token(Token = "0x60044AA")]
		[Address(RVA = "0xB343A8", Offset = "0xB343A8", VA = "0xB343A8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60044A0")]
	[Address(RVA = "0xB33BD4", Offset = "0xB33BD4", VA = "0xB33BD4")]
	internal AkMonitoringCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60044A1")]
	[Address(RVA = "0xB33C14", Offset = "0xB33C14", VA = "0xB33C14")]
	public AkMonitoringCallbackInfo()
	{
	}

	[Token(Token = "0x60044A2")]
	[Address(RVA = "0xB33D1C", Offset = "0xB33D1C", VA = "0xB33D1C")]
	internal static IntPtr getCPtr(AkMonitoringCallbackInfo obj)
	{
		return default;
	}

	[Token(Token = "0x60044A3")]
	[Address(RVA = "0xB33D6C", Offset = "0xB33D6C", VA = "0xB33D6C", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60044A4")]
	[Address(RVA = "0xB33DA0", Offset = "0xB33DA0", VA = "0xB33DA0", Slot = "1")]
	~AkMonitoringCallbackInfo()
	{
	}

	[Token(Token = "0x60044A5")]
	[Address(RVA = "0xB33E0C", Offset = "0xB33E0C", VA = "0xB33E0C", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
