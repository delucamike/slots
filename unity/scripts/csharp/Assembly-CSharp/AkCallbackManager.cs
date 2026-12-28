using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20009D5")]
public static class AkCallbackManager
{
	[Token(Token = "0x20009D6")]
	public delegate void EventCallback(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info);

	[Token(Token = "0x20009D7")]
	public delegate void MonitoringCallback(AkMonitorErrorCode in_errorCode, AkMonitorErrorLevel in_errorLevel, uint in_playingID, ulong in_gameObjID, string in_msg);

	[Token(Token = "0x20009D8")]
	public delegate void BankCallback(uint in_bankID, IntPtr in_InMemoryBankPtr, AKRESULT in_eLoadResult, uint in_memPoolId, object in_Cookie);

	[Token(Token = "0x20009D9")]
	public class EventCallbackPackage
	{
		[Token(Token = "0x4003241")]
		[FieldOffset(Offset = "0x10")]
		public bool m_bNotifyEndOfEvent;

		[Token(Token = "0x4003242")]
		[FieldOffset(Offset = "0x18")]
		public EventCallback m_Callback;

		[Token(Token = "0x4003243")]
		[FieldOffset(Offset = "0x20")]
		public object m_Cookie;

		[Token(Token = "0x4003244")]
		[FieldOffset(Offset = "0x28")]
		public uint m_playingID;

		[Token(Token = "0x6004693")]
		[Address(RVA = "0x1985904", Offset = "0x1985904", VA = "0x1985904")]
		public EventCallbackPackage()
		{
		}

		[Token(Token = "0x6004694")]
		[Address(RVA = "0x198590C", Offset = "0x198590C", VA = "0x198590C")]
		public static EventCallbackPackage Create(EventCallback in_cb, object in_cookie, ref uint io_Flags)
		{
			return null;
		}

		[Token(Token = "0x6004695")]
		[Address(RVA = "0x1985A44", Offset = "0x1985A44", VA = "0x1985A44", Slot = "1")]
		~EventCallbackPackage()
		{
		}
	}

	[Token(Token = "0x20009DA")]
	public class BankCallbackPackage
	{
		[Token(Token = "0x4003245")]
		[FieldOffset(Offset = "0x10")]
		public BankCallback m_Callback;

		[Token(Token = "0x4003246")]
		[FieldOffset(Offset = "0x18")]
		public object m_Cookie;

		[Token(Token = "0x6004696")]
		[Address(RVA = "0x19856A0", Offset = "0x19856A0", VA = "0x19856A0")]
		public BankCallbackPackage(BankCallback in_cb, object in_cookie)
		{
		}
	}

	[Token(Token = "0x20009DB")]
	public delegate AKRESULT BGMCallback(bool in_bOtherAudioPlaying, object in_Cookie);

	[Token(Token = "0x20009DC")]
	public class BGMCallbackPackage
	{
		[Token(Token = "0x4003247")]
		[FieldOffset(Offset = "0x10")]
		public BGMCallback m_Callback;

		[Token(Token = "0x4003248")]
		[FieldOffset(Offset = "0x18")]
		public object m_Cookie;

		[Token(Token = "0x600469B")]
		[Address(RVA = "0x1983A74", Offset = "0x1983A74", VA = "0x1983A74")]
		public BGMCallbackPackage()
		{
		}
	}

	[Token(Token = "0x4003231")]
	[FieldOffset(Offset = "0x0")]
	private static readonly AkEventCallbackInfo AkEventCallbackInfo;

	[Token(Token = "0x4003232")]
	[FieldOffset(Offset = "0x8")]
	private static readonly AkDynamicSequenceItemCallbackInfo AkDynamicSequenceItemCallbackInfo;

	[Token(Token = "0x4003233")]
	[FieldOffset(Offset = "0x10")]
	private static readonly AkMIDIEventCallbackInfo AkMIDIEventCallbackInfo;

	[Token(Token = "0x4003234")]
	[FieldOffset(Offset = "0x18")]
	private static readonly AkMarkerCallbackInfo AkMarkerCallbackInfo;

	[Token(Token = "0x4003235")]
	[FieldOffset(Offset = "0x20")]
	private static readonly AkDurationCallbackInfo AkDurationCallbackInfo;

	[Token(Token = "0x4003236")]
	[FieldOffset(Offset = "0x28")]
	private static readonly AkMusicSyncCallbackInfo AkMusicSyncCallbackInfo;

	[Token(Token = "0x4003237")]
	[FieldOffset(Offset = "0x30")]
	private static readonly AkMusicPlaylistCallbackInfo AkMusicPlaylistCallbackInfo;

	[Token(Token = "0x4003238")]
	[FieldOffset(Offset = "0x38")]
	private static readonly AkAudioSourceChangeCallbackInfo AkAudioSourceChangeCallbackInfo;

	[Token(Token = "0x4003239")]
	[FieldOffset(Offset = "0x40")]
	private static readonly AkMonitoringCallbackInfo AkMonitoringCallbackInfo;

	[Token(Token = "0x400323A")]
	[FieldOffset(Offset = "0x48")]
	private static readonly AkBankCallbackInfo AkBankCallbackInfo;

	[Token(Token = "0x400323B")]
	[FieldOffset(Offset = "0x50")]
	private static readonly Dictionary<int, EventCallbackPackage> m_mapEventCallbacks;

	[Token(Token = "0x400323C")]
	[FieldOffset(Offset = "0x58")]
	private static readonly Dictionary<int, BankCallbackPackage> m_mapBankCallbacks;

	[Token(Token = "0x400323D")]
	[FieldOffset(Offset = "0x60")]
	private static EventCallbackPackage m_LastAddedEventPackage;

	[Token(Token = "0x400323E")]
	[FieldOffset(Offset = "0x68")]
	private static IntPtr m_pNotifMem;

	[Token(Token = "0x400323F")]
	[FieldOffset(Offset = "0x70")]
	private static MonitoringCallback m_MonitoringCB;

	[Token(Token = "0x4003240")]
	[FieldOffset(Offset = "0x78")]
	private static BGMCallbackPackage ms_sourceChangeCallbackPkg;

	[Token(Token = "0x600467D")]
	[Address(RVA = "0x1982D54", Offset = "0x1982D54", VA = "0x1982D54")]
	public static void RemoveEventCallback(uint in_playingID)
	{
	}

	[Token(Token = "0x600467E")]
	[Address(RVA = "0x1982FF8", Offset = "0x1982FF8", VA = "0x1982FF8")]
	public static void RemoveEventCallbackCookie(object in_cookie)
	{
	}

	[Token(Token = "0x600467F")]
	[Address(RVA = "0x19832B8", Offset = "0x19832B8", VA = "0x19832B8")]
	public static void RemoveBankCallback(object in_cookie)
	{
	}

	[Token(Token = "0x6004680")]
	[Address(RVA = "0x1983578", Offset = "0x1983578", VA = "0x1983578")]
	public static void SetLastAddedPlayingID(uint in_playingID)
	{
	}

	[Token(Token = "0x6004681")]
	[Address(RVA = "0x1983648", Offset = "0x1983648", VA = "0x1983648")]
	public static AKRESULT Init(int BufferSize)
	{
		return default;
	}

	[Token(Token = "0x6004682")]
	[Address(RVA = "0x198378C", Offset = "0x198378C", VA = "0x198378C")]
	public static void Term()
	{
	}

	[Token(Token = "0x6004683")]
	[Address(RVA = "0x19838D0", Offset = "0x19838D0", VA = "0x19838D0")]
	public static void SetMonitoringCallback(AkMonitorErrorLevel in_Level, MonitoringCallback in_CB)
	{
	}

	[Token(Token = "0x6004684")]
	[Address(RVA = "0x19839C0", Offset = "0x19839C0", VA = "0x19839C0")]
	public static void SetBGMCallback(BGMCallback in_CB, object in_cookie)
	{
	}

	[Token(Token = "0x6004685")]
	[Address(RVA = "0x1983A7C", Offset = "0x1983A7C", VA = "0x1983A7C")]
	public static int PostCallbacks()
	{
		return default;
	}
}
