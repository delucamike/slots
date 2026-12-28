using System;
using Il2CppDummyDll;

[Token(Token = "0x20009A8")]
public class AkMusicPlaylistCallbackInfo : AkEventCallbackInfo
{
	[Token(Token = "0x4003172")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr swigCPtr;

	[Token(Token = "0x1700084E")]
	public uint playlistID
	{
		[Token(Token = "0x60044B1")]
		[Address(RVA = "0xB34ACC", Offset = "0xB34ACC", VA = "0xB34ACC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700084F")]
	public uint uNumPlaylistItems
	{
		[Token(Token = "0x60044B2")]
		[Address(RVA = "0xB34BCC", Offset = "0xB34BCC", VA = "0xB34BCC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000850")]
	public uint uPlaylistSelection
	{
		[Token(Token = "0x60044B3")]
		[Address(RVA = "0xB34CCC", Offset = "0xB34CCC", VA = "0xB34CCC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000851")]
	public uint uPlaylistItemDone
	{
		[Token(Token = "0x60044B4")]
		[Address(RVA = "0xB34DCC", Offset = "0xB34DCC", VA = "0xB34DCC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60044AB")]
	[Address(RVA = "0xB345B4", Offset = "0xB345B4", VA = "0xB345B4")]
	internal AkMusicPlaylistCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x60044AC")]
	[Address(RVA = "0xB346DC", Offset = "0xB346DC", VA = "0xB346DC")]
	public AkMusicPlaylistCallbackInfo()
	{
	}

	[Token(Token = "0x60044AD")]
	[Address(RVA = "0xB347D4", Offset = "0xB347D4", VA = "0xB347D4")]
	internal static IntPtr getCPtr(AkMusicPlaylistCallbackInfo obj)
	{
		return default;
	}

	[Token(Token = "0x60044AE")]
	[Address(RVA = "0xB34824", Offset = "0xB34824", VA = "0xB34824", Slot = "5")]
	internal override void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x60044AF")]
	[Address(RVA = "0xB348AC", Offset = "0xB348AC", VA = "0xB348AC", Slot = "1")]
	~AkMusicPlaylistCallbackInfo()
	{
	}

	[Token(Token = "0x60044B0")]
	[Address(RVA = "0xB34924", Offset = "0xB34924", VA = "0xB34924", Slot = "6")]
	public override void Dispose()
	{
	}
}
