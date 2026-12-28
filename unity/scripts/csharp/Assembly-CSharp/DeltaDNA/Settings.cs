using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x2000816")]
public class Settings
{
	[Token(Token = "0x4002972")]
	[FieldOffset(Offset = "0x0")]
	internal static readonly string SDK_VERSION;

	[Token(Token = "0x4002973")]
	[FieldOffset(Offset = "0x8")]
	internal static readonly string ENGAGE_API_VERSION;

	[Token(Token = "0x4002974")]
	[FieldOffset(Offset = "0x10")]
	internal static readonly string EVENT_STORAGE_PATH;

	[Token(Token = "0x4002975")]
	[FieldOffset(Offset = "0x18")]
	internal static readonly string ENGAGE_STORAGE_PATH;

	[Token(Token = "0x4002976")]
	[FieldOffset(Offset = "0x20")]
	internal static readonly string ACTIONS_STORAGE_PATH;

	[Token(Token = "0x4002977")]
	[FieldOffset(Offset = "0x28")]
	internal static readonly string LEGACY_SETTINGS_STORAGE_PATH;

	[Token(Token = "0x4002978")]
	[FieldOffset(Offset = "0x30")]
	internal static readonly string EVENT_TIMESTAMP_FORMAT;

	[Token(Token = "0x4002979")]
	[FieldOffset(Offset = "0x38")]
	internal static readonly string USERID_URL_PATTERN;

	[Token(Token = "0x400297A")]
	[FieldOffset(Offset = "0x40")]
	internal static readonly string COLLECT_URL_PATTERN;

	[Token(Token = "0x400297B")]
	[FieldOffset(Offset = "0x48")]
	internal static readonly string COLLECT_HASH_URL_PATTERN;

	[Token(Token = "0x400297C")]
	[FieldOffset(Offset = "0x50")]
	internal static readonly string ENGAGE_URL_PATTERN;

	[Token(Token = "0x400297D")]
	[FieldOffset(Offset = "0x58")]
	internal static readonly string ENGAGE_HASH_URL_PATTERN;

	[Token(Token = "0x400297E")]
	[FieldOffset(Offset = "0x10")]
	private bool _debugMode;

	[Token(Token = "0x1700050A")]
	[field: Token(Token = "0x400297F")]
	[field: FieldOffset(Offset = "0x11")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E230", Offset = "0x84E230")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E230", Offset = "0x84E230")]
	public bool OnFirstRunSendNewPlayerEvent
	{
		[Token(Token = "0x6002F7B")]
		[Address(RVA = "0xC7CB2C", Offset = "0xC7CB2C", VA = "0xC7CB2C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E5F0", Offset = "0x84E5F0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F7C")]
		[Address(RVA = "0xC98F74", Offset = "0xC98F74", VA = "0xC98F74")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E600", Offset = "0x84E600")]
		set
		{
		}
	}

	[Token(Token = "0x1700050B")]
	[field: Token(Token = "0x4002980")]
	[field: FieldOffset(Offset = "0x12")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E26C", Offset = "0x84E26C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E26C", Offset = "0x84E26C")]
	public bool OnInitSendClientDeviceEvent
	{
		[Token(Token = "0x6002F7D")]
		[Address(RVA = "0xC7CB3C", Offset = "0xC7CB3C", VA = "0xC7CB3C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E610", Offset = "0x84E610")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F7E")]
		[Address(RVA = "0xC98F80", Offset = "0xC98F80", VA = "0xC98F80")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E620", Offset = "0x84E620")]
		set
		{
		}
	}

	[Token(Token = "0x1700050C")]
	[field: Token(Token = "0x4002981")]
	[field: FieldOffset(Offset = "0x13")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E2A8", Offset = "0x84E2A8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E2A8", Offset = "0x84E2A8")]
	public bool OnInitSendGameStartedEvent
	{
		[Token(Token = "0x6002F7F")]
		[Address(RVA = "0xC7CB34", Offset = "0xC7CB34", VA = "0xC7CB34")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E630", Offset = "0x84E630")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F80")]
		[Address(RVA = "0xC98F8C", Offset = "0xC98F8C", VA = "0xC98F8C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E640", Offset = "0x84E640")]
		set
		{
		}
	}

	[Token(Token = "0x1700050D")]
	public bool DebugMode
	{
		[Token(Token = "0x6002F81")]
		[Address(RVA = "0xC98FF0", Offset = "0xC98FF0", VA = "0xC98FF0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F82")]
		[Address(RVA = "0xC98EEC", Offset = "0xC98EEC", VA = "0xC98EEC")]
		set
		{
		}
	}

	[Token(Token = "0x1700050E")]
	[field: Token(Token = "0x4002982")]
	[field: FieldOffset(Offset = "0x14")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E2E4", Offset = "0x84E2E4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E2E4", Offset = "0x84E2E4")]
	public float HttpRequestRetryDelaySeconds
	{
		[Token(Token = "0x6002F83")]
		[Address(RVA = "0xC7E734", Offset = "0xC7E734", VA = "0xC7E734")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E650", Offset = "0x84E650")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F84")]
		[Address(RVA = "0xC98F98", Offset = "0xC98F98", VA = "0xC98F98")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E660", Offset = "0x84E660")]
		set
		{
		}
	}

	[Token(Token = "0x1700050F")]
	[field: Token(Token = "0x4002983")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E320", Offset = "0x84E320")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E320", Offset = "0x84E320")]
	public int HttpRequestMaxRetries
	{
		[Token(Token = "0x6002F85")]
		[Address(RVA = "0xC7E72C", Offset = "0xC7E72C", VA = "0xC7E72C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E670", Offset = "0x84E670")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F86")]
		[Address(RVA = "0xC98FA0", Offset = "0xC98FA0", VA = "0xC98FA0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E680", Offset = "0x84E680")]
		set
		{
		}
	}

	[Token(Token = "0x17000510")]
	[field: Token(Token = "0x4002984")]
	[field: FieldOffset(Offset = "0x1C")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E35C", Offset = "0x84E35C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E35C", Offset = "0x84E35C")]
	public int HttpRequestCollectTimeoutSeconds
	{
		[Token(Token = "0x6002F87")]
		[Address(RVA = "0xC89160", Offset = "0xC89160", VA = "0xC89160")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E690", Offset = "0x84E690")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F88")]
		[Address(RVA = "0xC98FA8", Offset = "0xC98FA8", VA = "0xC98FA8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E6A0", Offset = "0x84E6A0")]
		set
		{
		}
	}

	[Token(Token = "0x17000511")]
	[field: Token(Token = "0x4002985")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E398", Offset = "0x84E398")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E398", Offset = "0x84E398")]
	public int HttpRequestEngageTimeoutSeconds
	{
		[Token(Token = "0x6002F89")]
		[Address(RVA = "0xC80F64", Offset = "0xC80F64", VA = "0xC80F64")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E6B0", Offset = "0x84E6B0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F8A")]
		[Address(RVA = "0xC98FB0", Offset = "0xC98FB0", VA = "0xC98FB0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E6C0", Offset = "0x84E6C0")]
		set
		{
		}
	}

	[Token(Token = "0x17000512")]
	[field: Token(Token = "0x4002986")]
	[field: FieldOffset(Offset = "0x24")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E3D4", Offset = "0x84E3D4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E3D4", Offset = "0x84E3D4")]
	public bool BackgroundEventUpload
	{
		[Token(Token = "0x6002F8B")]
		[Address(RVA = "0xC79FC8", Offset = "0xC79FC8", VA = "0xC79FC8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E6D0", Offset = "0x84E6D0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F8C")]
		[Address(RVA = "0xC98FB8", Offset = "0xC98FB8", VA = "0xC98FB8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E6E0", Offset = "0x84E6E0")]
		set
		{
		}
	}

	[Token(Token = "0x17000513")]
	[field: Token(Token = "0x4002987")]
	[field: FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E410", Offset = "0x84E410")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E410", Offset = "0x84E410")]
	public int BackgroundEventUploadStartDelaySeconds
	{
		[Token(Token = "0x6002F8D")]
		[Address(RVA = "0xC79FD0", Offset = "0xC79FD0", VA = "0xC79FD0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E6F0", Offset = "0x84E6F0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F8E")]
		[Address(RVA = "0xC98FC4", Offset = "0xC98FC4", VA = "0xC98FC4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E700", Offset = "0x84E700")]
		set
		{
		}
	}

	[Token(Token = "0x17000514")]
	[field: Token(Token = "0x4002988")]
	[field: FieldOffset(Offset = "0x2C")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E44C", Offset = "0x84E44C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E44C", Offset = "0x84E44C")]
	public int BackgroundEventUploadRepeatRateSeconds
	{
		[Token(Token = "0x6002F8F")]
		[Address(RVA = "0xC79FD8", Offset = "0xC79FD8", VA = "0xC79FD8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E710", Offset = "0x84E710")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F90")]
		[Address(RVA = "0xC98FCC", Offset = "0xC98FCC", VA = "0xC98FCC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E720", Offset = "0x84E720")]
		set
		{
		}
	}

	[Token(Token = "0x17000515")]
	[field: Token(Token = "0x4002989")]
	[field: FieldOffset(Offset = "0x30")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E488", Offset = "0x84E488")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E488", Offset = "0x84E488")]
	public bool UseEventStore
	{
		[Token(Token = "0x6002F91")]
		[Address(RVA = "0xC78508", Offset = "0xC78508", VA = "0xC78508")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E730", Offset = "0x84E730")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F92")]
		[Address(RVA = "0xC78510", Offset = "0xC78510", VA = "0xC78510")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E740", Offset = "0x84E740")]
		set
		{
		}
	}

	[Token(Token = "0x17000516")]
	[field: Token(Token = "0x400298A")]
	[field: FieldOffset(Offset = "0x34")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E4C4", Offset = "0x84E4C4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E4C4", Offset = "0x84E4C4")]
	public int SessionTimeoutSeconds
	{
		[Token(Token = "0x6002F93")]
		[Address(RVA = "0xC794B0", Offset = "0xC794B0", VA = "0xC794B0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E750", Offset = "0x84E750")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F94")]
		[Address(RVA = "0xC98FD4", Offset = "0xC98FD4", VA = "0xC98FD4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E760", Offset = "0x84E760")]
		set
		{
		}
	}

	[Token(Token = "0x17000517")]
	[field: Token(Token = "0x400298B")]
	[field: FieldOffset(Offset = "0x38")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E500", Offset = "0x84E500")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E500", Offset = "0x84E500")]
	public int EngageCacheExpirySeconds
	{
		[Token(Token = "0x6002F95")]
		[Address(RVA = "0xC82048", Offset = "0xC82048", VA = "0xC82048")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E770", Offset = "0x84E770")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F96")]
		[Address(RVA = "0xC98FDC", Offset = "0xC98FDC", VA = "0xC98FDC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E780", Offset = "0x84E780")]
		set
		{
		}
	}

	[Token(Token = "0x17000518")]
	[field: Token(Token = "0x400298C")]
	[field: FieldOffset(Offset = "0x3C")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E53C", Offset = "0x84E53C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E53C", Offset = "0x84E53C")]
	public bool AdvertiserGdprUserConsent
	{
		[Token(Token = "0x6002F97")]
		[Address(RVA = "0xC98FF8", Offset = "0xC98FF8", VA = "0xC98FF8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E790", Offset = "0x84E790")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F98")]
		[Address(RVA = "0xC99000", Offset = "0xC99000", VA = "0xC99000")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E7A0", Offset = "0x84E7A0")]
		set
		{
		}
	}

	[Token(Token = "0x17000519")]
	[field: Token(Token = "0x400298D")]
	[field: FieldOffset(Offset = "0x3D")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E578", Offset = "0x84E578")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E578", Offset = "0x84E578")]
	public bool AdvertiserGdprAgeRestrictedUser
	{
		[Token(Token = "0x6002F99")]
		[Address(RVA = "0xC9900C", Offset = "0xC9900C", VA = "0xC9900C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E7B0", Offset = "0x84E7B0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F9A")]
		[Address(RVA = "0xC99014", Offset = "0xC99014", VA = "0xC99014")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E7C0", Offset = "0x84E7C0")]
		set
		{
		}
	}

	[Token(Token = "0x1700051A")]
	[field: Token(Token = "0x400298E")]
	[field: FieldOffset(Offset = "0x3E")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E5B4", Offset = "0x84E5B4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E5B4", Offset = "0x84E5B4")]
	public bool MultipleActionsForEventTriggerEnabled
	{
		[Token(Token = "0x6002F9B")]
		[Address(RVA = "0xC8446C", Offset = "0xC8446C", VA = "0xC8446C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E7D0", Offset = "0x84E7D0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F9C")]
		[Address(RVA = "0xC98FE4", Offset = "0xC98FE4", VA = "0xC98FE4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E7E0", Offset = "0x84E7E0")]
		set
		{
		}
	}

	[Token(Token = "0x6002F7A")]
	[Address(RVA = "0xC74C24", Offset = "0xC74C24", VA = "0xC74C24")]
	internal Settings()
	{
	}
}
