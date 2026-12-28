using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x20007FA")]
public class DDNA : Singleton<DDNA>
{
	[Token(Token = "0x40028AC")]
	internal const string PF_KEY_USER_ID = "DDSDK_USER_ID";

	[Token(Token = "0x40028AD")]
	internal const string PF_KEY_FIRST_SESSION = "DDSDK_FIRST_SESSION";

	[Token(Token = "0x40028AE")]
	internal const string PF_KEY_LAST_SESSION = "DDSDK_LAST_SESSION";

	[Token(Token = "0x40028AF")]
	internal const string PF_KEY_CROSS_GAME_USER_ID = "DDSDK_CROSS_GAME_USER_ID";

	[Token(Token = "0x40028B0")]
	internal const string PF_KEY_ADVERTISING_ID = "DDSDK_ADVERTISING_ID";

	[Token(Token = "0x40028B1")]
	internal const string PF_KEY_FORGET_ME = "DDSDK_FORGET_ME";

	[Token(Token = "0x40028B2")]
	internal const string PF_KEY_FORGOTTEN = "DDSK_FORGOTTEN";

	[Token(Token = "0x40028B3")]
	internal const string PF_KEY_ACTIONS_SALT = "DDSDK_ACTIONS_SALT";

	[Token(Token = "0x40028B4")]
	[FieldOffset(Offset = "0x0")]
	private static object _lock;

	[Token(Token = "0x40028B5")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CAD8", Offset = "0x84CAD8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84CAD8", Offset = "0x84CAD8")]
	private Action m_OnNewSession;

	[Token(Token = "0x40028B6")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CB14", Offset = "0x84CB14")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84CB14", Offset = "0x84CB14")]
	private Action<bool> m_OnSessionConfigured;

	[Token(Token = "0x40028B7")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CB50", Offset = "0x84CB50")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84CB50", Offset = "0x84CB50")]
	private Action m_OnSessionConfigurationFailed;

	[Token(Token = "0x40028B8")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CB8C", Offset = "0x84CB8C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84CB8C", Offset = "0x84CB8C")]
	private Action m_OnImageCachePopulated;

	[Token(Token = "0x40028B9")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CBC8", Offset = "0x84CBC8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84CBC8", Offset = "0x84CBC8")]
	private Action<string> m_OnImageCachingFailed;

	[Token(Token = "0x40028BA")]
	[FieldOffset(Offset = "0x40")]
	private DDNABase delegated;

	[Token(Token = "0x40028BB")]
	[FieldOffset(Offset = "0x48")]
	private string collectURL;

	[Token(Token = "0x40028BC")]
	[FieldOffset(Offset = "0x50")]
	private string engageURL;

	[Token(Token = "0x170004C3")]
	[field: Token(Token = "0x40028BD")]
	[field: FieldOffset(Offset = "0x58")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CC04", Offset = "0x84CC04")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84CC04", Offset = "0x84CC04")]
	public Settings Settings
	{
		[Token(Token = "0x6002E00")]
		[Address(RVA = "0xC77784", Offset = "0xC77784", VA = "0xC77784")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CE54", Offset = "0x84CE54")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E01")]
		[Address(RVA = "0xC74C9C", Offset = "0xC74C9C", VA = "0xC74C9C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CE64", Offset = "0x84CE64")]
		set
		{
		}
	}

	[Token(Token = "0x170004C4")]
	[field: Token(Token = "0x40028BE")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CC40", Offset = "0x84CC40")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84CC40", Offset = "0x84CC40")]
	public AndroidNotifications AndroidNotifications
	{
		[Token(Token = "0x6002E02")]
		[Address(RVA = "0xC7778C", Offset = "0xC7778C", VA = "0xC7778C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CE74", Offset = "0x84CE74")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E03")]
		[Address(RVA = "0xC75D8C", Offset = "0xC75D8C", VA = "0xC75D8C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CE84", Offset = "0x84CE84")]
		private set
		{
		}
	}

	[Token(Token = "0x170004C5")]
	[field: Token(Token = "0x40028BF")]
	[field: FieldOffset(Offset = "0x68")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CC7C", Offset = "0x84CC7C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84CC7C", Offset = "0x84CC7C")]
	public IosNotifications IosNotifications
	{
		[Token(Token = "0x6002E04")]
		[Address(RVA = "0xC77794", Offset = "0xC77794", VA = "0xC77794")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CE94", Offset = "0x84CE94")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E05")]
		[Address(RVA = "0xC75D84", Offset = "0xC75D84", VA = "0xC75D84")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CEA4", Offset = "0x84CEA4")]
		private set
		{
		}
	}

	[Token(Token = "0x170004C6")]
	public EngageFactory EngageFactory
	{
		[Token(Token = "0x6002E06")]
		[Address(RVA = "0xC7779C", Offset = "0xC7779C", VA = "0xC7779C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004C7")]
	[field: Token(Token = "0x40028C0")]
	[field: FieldOffset(Offset = "0x70")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CCB8", Offset = "0x84CCB8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84CCB8", Offset = "0x84CCB8")]
	public string EnvironmentKey
	{
		[Token(Token = "0x6002E07")]
		[Address(RVA = "0xC777CC", Offset = "0xC777CC", VA = "0xC777CC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CEB4", Offset = "0x84CEB4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E08")]
		[Address(RVA = "0xC769D8", Offset = "0xC769D8", VA = "0xC769D8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CEC4", Offset = "0x84CEC4")]
		private set
		{
		}
	}

	[Token(Token = "0x170004C8")]
	public string CollectURL
	{
		[Token(Token = "0x6002E09")]
		[Address(RVA = "0xC777D4", Offset = "0xC777D4", VA = "0xC777D4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E0A")]
		[Address(RVA = "0xC769E0", Offset = "0xC769E0", VA = "0xC769E0")]
		private set
		{
		}
	}

	[Token(Token = "0x170004C9")]
	public string EngageURL
	{
		[Token(Token = "0x6002E0B")]
		[Address(RVA = "0xC777DC", Offset = "0xC777DC", VA = "0xC777DC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E0C")]
		[Address(RVA = "0xC76A0C", Offset = "0xC76A0C", VA = "0xC76A0C")]
		private set
		{
		}
	}

	[Token(Token = "0x170004CA")]
	[field: Token(Token = "0x40028C1")]
	[field: FieldOffset(Offset = "0x78")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CCF4", Offset = "0x84CCF4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84CCF4", Offset = "0x84CCF4")]
	public string SessionID
	{
		[Token(Token = "0x6002E0D")]
		[Address(RVA = "0xC777E4", Offset = "0xC777E4", VA = "0xC777E4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CED4", Offset = "0x84CED4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E0E")]
		[Address(RVA = "0xC76D14", Offset = "0xC76D14", VA = "0xC76D14")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CEE4", Offset = "0x84CEE4")]
		private set
		{
		}
	}

	[Token(Token = "0x170004CB")]
	public string UserID
	{
		[Token(Token = "0x6002E0F")]
		[Address(RVA = "0xC76778", Offset = "0xC76778", VA = "0xC76778")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E10")]
		[Address(RVA = "0xC76894", Offset = "0xC76894", VA = "0xC76894")]
		private set
		{
		}
	}

	[Token(Token = "0x170004CC")]
	public bool HasStarted
	{
		[Token(Token = "0x6002E11")]
		[Address(RVA = "0xC77254", Offset = "0xC77254", VA = "0xC77254")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170004CD")]
	public bool IsUploading
	{
		[Token(Token = "0x6002E12")]
		[Address(RVA = "0xC777EC", Offset = "0xC777EC", VA = "0xC777EC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170004CE")]
	[field: Token(Token = "0x40028C2")]
	[field: FieldOffset(Offset = "0x80")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CD30", Offset = "0x84CD30")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84CD30", Offset = "0x84CD30")]
	public string HashSecret
	{
		[Token(Token = "0x6002E13")]
		[Address(RVA = "0xC77820", Offset = "0xC77820", VA = "0xC77820")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CEF4", Offset = "0x84CEF4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E14")]
		[Address(RVA = "0xC76A48", Offset = "0xC76A48", VA = "0xC76A48")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CF04", Offset = "0x84CF04")]
		set
		{
		}
	}

	[Token(Token = "0x170004CF")]
	[field: Token(Token = "0x40028C3")]
	[field: FieldOffset(Offset = "0x88")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CD6C", Offset = "0x84CD6C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84CD6C", Offset = "0x84CD6C")]
	public string ClientVersion
	{
		[Token(Token = "0x6002E15")]
		[Address(RVA = "0xC77828", Offset = "0xC77828", VA = "0xC77828")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CF14", Offset = "0x84CF14")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E16")]
		[Address(RVA = "0xC76A50", Offset = "0xC76A50", VA = "0xC76A50")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CF24", Offset = "0x84CF24")]
		set
		{
		}
	}

	[Token(Token = "0x170004D0")]
	[field: Token(Token = "0x40028C4")]
	[field: FieldOffset(Offset = "0x90")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CDA8", Offset = "0x84CDA8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84CDA8", Offset = "0x84CDA8")]
	public string Platform
	{
		[Token(Token = "0x6002E17")]
		[Address(RVA = "0xC76A38", Offset = "0xC76A38", VA = "0xC76A38")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CF34", Offset = "0x84CF34")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E18")]
		[Address(RVA = "0xC76A40", Offset = "0xC76A40", VA = "0xC76A40")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CF44", Offset = "0x84CF44")]
		set
		{
		}
	}

	[Token(Token = "0x170004D1")]
	public string CrossGameUserID
	{
		[Token(Token = "0x6002E19")]
		[Address(RVA = "0xC77830", Offset = "0xC77830", VA = "0xC77830")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E1A")]
		[Address(RVA = "0xC77864", Offset = "0xC77864", VA = "0xC77864")]
		set
		{
		}
	}

	[Token(Token = "0x170004D2")]
	public string AndroidRegistrationID
	{
		[Token(Token = "0x6002E1B")]
		[Address(RVA = "0xC778A0", Offset = "0xC778A0", VA = "0xC778A0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E1C")]
		[Address(RVA = "0xC778D4", Offset = "0xC778D4", VA = "0xC778D4")]
		set
		{
		}
	}

	[Token(Token = "0x170004D3")]
	public string PushNotificationToken
	{
		[Token(Token = "0x6002E1D")]
		[Address(RVA = "0xC77910", Offset = "0xC77910", VA = "0xC77910")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E1E")]
		[Address(RVA = "0xC77944", Offset = "0xC77944", VA = "0xC77944")]
		set
		{
		}
	}

	[Token(Token = "0x1400010A")]
	public event Action OnNewSession
	{
		[Token(Token = "0x6002DDD")]
		[Address(RVA = "0xC74CA4", Offset = "0xC74CA4", VA = "0xC74CA4")]
		add
		{
		}
		[Token(Token = "0x6002DDE")]
		[Address(RVA = "0xC74D8C", Offset = "0xC74D8C", VA = "0xC74D8C")]
		remove
		{
		}
	}

	[Token(Token = "0x1400010B")]
	public event Action<bool> OnSessionConfigured
	{
		[Token(Token = "0x6002DDF")]
		[Address(RVA = "0xC74E74", Offset = "0xC74E74", VA = "0xC74E74")]
		add
		{
		}
		[Token(Token = "0x6002DE0")]
		[Address(RVA = "0xC74F5C", Offset = "0xC74F5C", VA = "0xC74F5C")]
		remove
		{
		}
	}

	[Token(Token = "0x1400010C")]
	public event Action OnSessionConfigurationFailed
	{
		[Token(Token = "0x6002DE1")]
		[Address(RVA = "0xC75044", Offset = "0xC75044", VA = "0xC75044")]
		add
		{
		}
		[Token(Token = "0x6002DE2")]
		[Address(RVA = "0xC7512C", Offset = "0xC7512C", VA = "0xC7512C")]
		remove
		{
		}
	}

	[Token(Token = "0x1400010D")]
	public event Action OnImageCachePopulated
	{
		[Token(Token = "0x6002DE3")]
		[Address(RVA = "0xC75214", Offset = "0xC75214", VA = "0xC75214")]
		add
		{
		}
		[Token(Token = "0x6002DE4")]
		[Address(RVA = "0xC752FC", Offset = "0xC752FC", VA = "0xC752FC")]
		remove
		{
		}
	}

	[Token(Token = "0x1400010E")]
	public event Action<string> OnImageCachingFailed
	{
		[Token(Token = "0x6002DE5")]
		[Address(RVA = "0xC753E4", Offset = "0xC753E4", VA = "0xC753E4")]
		add
		{
		}
		[Token(Token = "0x6002DE6")]
		[Address(RVA = "0xC754CC", Offset = "0xC754CC", VA = "0xC754CC")]
		remove
		{
		}
	}

	[Token(Token = "0x6002DDC")]
	[Address(RVA = "0xC74B94", Offset = "0xC74B94", VA = "0xC74B94")]
	protected DDNA()
	{
	}

	[Token(Token = "0x6002DE7")]
	[Address(RVA = "0xC755B4", Offset = "0xC755B4", VA = "0xC755B4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6002DE8")]
	[Address(RVA = "0xC755B8", Offset = "0xC755B8", VA = "0xC755B8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6002DE9")]
	[Address(RVA = "0xC755BC", Offset = "0xC755BC", VA = "0xC755BC")]
	internal void Awake()
	{
	}

	[Token(Token = "0x6002DEA")]
	[Address(RVA = "0xC75D94", Offset = "0xC75D94", VA = "0xC75D94")]
	public void StartSDK()
	{
	}

	[Token(Token = "0x6002DEB")]
	[Address(RVA = "0xC75D9C", Offset = "0xC75D9C", VA = "0xC75D9C")]
	public void StartSDK(string userID)
	{
	}

	[Token(Token = "0x6002DEC")]
	[Address(RVA = "0xC76770", Offset = "0xC76770", VA = "0xC76770")]
	public void StartSDK(Configuration config)
	{
	}

	[Token(Token = "0x6002DED")]
	[Address(RVA = "0xC7626C", Offset = "0xC7626C", VA = "0xC7626C")]
	public void StartSDK(Configuration config, string userID)
	{
	}

	[Token(Token = "0x6002DEE")]
	[Address(RVA = "0xC76A58", Offset = "0xC76A58", VA = "0xC76A58")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x84CDE4", Offset = "0x84CDE4")]
	public void StartSDK(string envKey, string collectURL, string engageURL)
	{
	}

	[Token(Token = "0x6002DEF")]
	[Address(RVA = "0xC76A60", Offset = "0xC76A60", VA = "0xC76A60")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x84CE1C", Offset = "0x84CE1C")]
	public void StartSDK(string envKey, string collectURL, string engageURL, string userID)
	{
	}

	[Token(Token = "0x6002DF0")]
	[Address(RVA = "0xC76A68", Offset = "0xC76A68", VA = "0xC76A68")]
	public void NewSession()
	{
	}

	[Token(Token = "0x6002DF1")]
	[Address(RVA = "0xC76D4C", Offset = "0xC76D4C", VA = "0xC76D4C")]
	public void StopSDK()
	{
	}

	[Token(Token = "0x6002DF2")]
	public EventAction RecordEvent<T>(T gameEvent) where T : GameEvent<T>
	{
		return null;
	}

	[Token(Token = "0x6002DF3")]
	[Address(RVA = "0xC76E30", Offset = "0xC76E30", VA = "0xC76E30")]
	public EventAction RecordEvent(string eventName)
	{
		return null;
	}

	[Token(Token = "0x6002DF4")]
	[Address(RVA = "0xC76E68", Offset = "0xC76E68", VA = "0xC76E68")]
	public EventAction RecordEvent(string eventName, Dictionary<string, object> eventParams)
	{
		return null;
	}

	[Token(Token = "0x6002DF5")]
	[Address(RVA = "0xC76EB0", Offset = "0xC76EB0", VA = "0xC76EB0")]
	public void RequestEngagement(Engagement engagement, Action<Dictionary<string, object>> callback)
	{
	}

	[Token(Token = "0x6002DF6")]
	[Address(RVA = "0xC76EF8", Offset = "0xC76EF8", VA = "0xC76EF8")]
	public void RequestEngagement(Engagement engagement, Action<Engagement> onCompleted, Action<Exception> onError)
	{
	}

	[Token(Token = "0x6002DF7")]
	[Address(RVA = "0xC76F48", Offset = "0xC76F48", VA = "0xC76F48")]
	public void RecordPushNotification(Dictionary<string, object> payload)
	{
	}

	[Token(Token = "0x6002DF8")]
	[Address(RVA = "0xC76D1C", Offset = "0xC76D1C", VA = "0xC76D1C")]
	public void RequestSessionConfiguration()
	{
	}

	[Token(Token = "0x6002DF9")]
	[Address(RVA = "0xC76F80", Offset = "0xC76F80", VA = "0xC76F80")]
	public void Upload()
	{
	}

	[Token(Token = "0x6002DFA")]
	[Address(RVA = "0xC76FB4", Offset = "0xC76FB4", VA = "0xC76FB4")]
	public void DownloadImageAssets()
	{
	}

	[Token(Token = "0x6002DFB")]
	[Address(RVA = "0xC76FE8", Offset = "0xC76FE8", VA = "0xC76FE8")]
	public void ClearPersistentData()
	{
	}

	[Token(Token = "0x6002DFC")]
	[Address(RVA = "0xC77288", Offset = "0xC77288", VA = "0xC77288")]
	public void ForgetMe()
	{
	}

	[Token(Token = "0x6002DFD")]
	[Address(RVA = "0xC77428", Offset = "0xC77428", VA = "0xC77428")]
	public void UseCollectTimestamp(bool useCollect)
	{
	}

	[Token(Token = "0x6002DFE")]
	[Address(RVA = "0xC7761C", Offset = "0xC7761C", VA = "0xC7761C")]
	public void SetTimestampFunc(Func<DateTime?> TimestampFunc)
	{
	}

	[Token(Token = "0x6002DFF")]
	[Address(RVA = "0xC776B4", Offset = "0xC776B4", VA = "0xC776B4")]
	public void SetLoggingLevel(Logger.Level level)
	{
	}

	[Token(Token = "0x6002E1F")]
	[Address(RVA = "0xC77980", Offset = "0xC77980", VA = "0xC77980", Slot = "4")]
	public override void OnDestroy()
	{
	}

	[Token(Token = "0x6002E20")]
	[Address(RVA = "0xC779F8", Offset = "0xC779F8", VA = "0xC779F8")]
	private void OnApplicationPause(bool pauseStatus)
	{
	}

	[Token(Token = "0x6002E21")]
	[Address(RVA = "0xC77A44", Offset = "0xC77A44", VA = "0xC77A44", Slot = "5")]
	internal virtual ImageMessageStore GetImageMessageStore()
	{
		return null;
	}

	[Token(Token = "0x6002E22")]
	[Address(RVA = "0xC77A74", Offset = "0xC77A74", VA = "0xC77A74")]
	internal string ResolveEngageURL(string httpBody)
	{
		return null;
	}

	[Token(Token = "0x6002E23")]
	[Address(RVA = "0xC77E04", Offset = "0xC77E04", VA = "0xC77E04")]
	internal void NotifyOnSessionConfigured(bool cached)
	{
	}

	[Token(Token = "0x6002E24")]
	[Address(RVA = "0xC77E78", Offset = "0xC77E78", VA = "0xC77E78")]
	internal void NotifyOnSessionConfigurationFailed()
	{
	}

	[Token(Token = "0x6002E25")]
	[Address(RVA = "0xC77E8C", Offset = "0xC77E8C", VA = "0xC77E8C")]
	internal void NotifyOnImageCachePopulated()
	{
	}

	[Token(Token = "0x6002E26")]
	[Address(RVA = "0xC77EA0", Offset = "0xC77EA0", VA = "0xC77EA0")]
	internal void NotifyOnImageCachingFailed(string cause)
	{
	}

	[Token(Token = "0x6002E27")]
	[Address(RVA = "0xC76C90", Offset = "0xC76C90", VA = "0xC76C90")]
	private string GenerateSessionID()
	{
		return null;
	}

	[Token(Token = "0x6002E28")]
	[Address(RVA = "0xC76810", Offset = "0xC76810", VA = "0xC76810")]
	private string GenerateUserID()
	{
		return null;
	}

	[Token(Token = "0x6002E29")]
	[Address(RVA = "0xC77BA0", Offset = "0xC77BA0", VA = "0xC77BA0")]
	internal static string GenerateHash(string data, string secret)
	{
		return null;
	}

	[Token(Token = "0x6002E2A")]
	[Address(RVA = "0xC77D38", Offset = "0xC77D38", VA = "0xC77D38")]
	internal static string FormatURI(string uriPattern, string apiHost, string envKey, string hash)
	{
		return null;
	}
}
