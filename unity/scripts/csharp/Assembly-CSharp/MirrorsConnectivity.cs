using Il2CppDummyDll;

[Token(Token = "0x2000640")]
public static class MirrorsConnectivity
{
	[Token(Token = "0x2000641")]
	public delegate void OnConnectivityStatusHandler(ConnectivityStatus oldStatus, ConnectivityStatus newStatus);

	[Token(Token = "0x4002403")]
	[FieldOffset(Offset = "0x0")]
	private static ConnectivityStatus _status;

	[Token(Token = "0x4002404")]
	[FieldOffset(Offset = "0x4")]
	private static float _lastDetectTime;

	[Token(Token = "0x4002405")]
	[FieldOffset(Offset = "0x8")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845CC4", Offset = "0x845CC4")]
	[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845CC4", Offset = "0x845CC4")]
	private static OnConnectivityStatusHandler m_OnConnectivityStatusUpdated;

	[Token(Token = "0x1700032C")]
	public static ConnectivityStatus Status
	{
		[Token(Token = "0x600240C")]
		[Address(RVA = "0x18B8CF0", Offset = "0x18B8CF0", VA = "0x18B8CF0")]
		get
		{
			return default;
		}
		[Token(Token = "0x600240D")]
		[Address(RVA = "0x18B8D58", Offset = "0x18B8D58", VA = "0x18B8D58")]
		set
		{
		}
	}

	[Token(Token = "0x140000E6")]
	public static event OnConnectivityStatusHandler OnConnectivityStatusUpdated
	{
		[Token(Token = "0x600240A")]
		[Address(RVA = "0x18B8A78", Offset = "0x18B8A78", VA = "0x18B8A78")]
		add
		{
		}
		[Token(Token = "0x600240B")]
		[Address(RVA = "0x18B8BB4", Offset = "0x18B8BB4", VA = "0x18B8BB4")]
		remove
		{
		}
	}

	[Token(Token = "0x600240E")]
	[Address(RVA = "0x18B902C", Offset = "0x18B902C", VA = "0x18B902C")]
	public static void Detect(bool force = false)
	{
	}

	[Token(Token = "0x6002410")]
	[Address(RVA = "0x18B9290", Offset = "0x18B9290", VA = "0x18B9290")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845D00", Offset = "0x845D00")]
	private static void _003COnConnectivityStatusUpdated_003Em__0(ConnectivityStatus P_0, ConnectivityStatus P_1)
	{
	}
}
