using Il2CppDummyDll;

[Token(Token = "0x2000726")]
public class RemoteIOSNotificationManager
{
	[Token(Token = "0x40025D4")]
	[FieldOffset(Offset = "0x0")]
	private static RemoteIOSNotificationManager sInstance;

	[Token(Token = "0x170003B9")]
	public static RemoteIOSNotificationManager Instance
	{
		[Token(Token = "0x60027EB")]
		[Address(RVA = "0xA20FCC", Offset = "0xA20FCC", VA = "0xA20FCC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003BA")]
	[field: Token(Token = "0x40025D5")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x847430", Offset = "0x847430")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x847430", Offset = "0x847430")]
	public string IOSToken
	{
		[Token(Token = "0x60027EC")]
		[Address(RVA = "0xA210B0", Offset = "0xA210B0", VA = "0xA210B0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8474A8", Offset = "0x8474A8")]
		get
		{
			return null;
		}
		[Token(Token = "0x60027ED")]
		[Address(RVA = "0xA210B8", Offset = "0xA210B8", VA = "0xA210B8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8474B8", Offset = "0x8474B8")]
		private set
		{
		}
	}

	[Token(Token = "0x170003BB")]
	[field: Token(Token = "0x40025D6")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84746C", Offset = "0x84746C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84746C", Offset = "0x84746C")]
	private bool pollIOSToken
	{
		[Token(Token = "0x60027EE")]
		[Address(RVA = "0xA210C0", Offset = "0xA210C0", VA = "0xA210C0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8474C8", Offset = "0x8474C8")]
		get
		{
			return default;
		}
		[Token(Token = "0x60027EF")]
		[Address(RVA = "0xA210C8", Offset = "0xA210C8", VA = "0xA210C8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8474D8", Offset = "0x8474D8")]
		set
		{
		}
	}

	[Token(Token = "0x60027EA")]
	[Address(RVA = "0xA20FC4", Offset = "0xA20FC4", VA = "0xA20FC4")]
	public RemoteIOSNotificationManager()
	{
	}

	[Token(Token = "0x60027F0")]
	[Address(RVA = "0xA210A8", Offset = "0xA210A8", VA = "0xA210A8")]
	private void Initialize()
	{
	}

	[Token(Token = "0x60027F1")]
	[Address(RVA = "0xA210D4", Offset = "0xA210D4", VA = "0xA210D4")]
	private void Update()
	{
	}

	[Token(Token = "0x60027F2")]
	[Address(RVA = "0xA210D8", Offset = "0xA210D8", VA = "0xA210D8")]
	public void GetIOSDeviceToken()
	{
	}

	[Token(Token = "0x60027F3")]
	[Address(RVA = "0xA210DC", Offset = "0xA210DC", VA = "0xA210DC")]
	private void RegisterIOSDevice()
	{
	}

	[Token(Token = "0x60027F4")]
	[Address(RVA = "0xA210E0", Offset = "0xA210E0", VA = "0xA210E0")]
	private void UnregisterIOSDevice()
	{
	}

	[Token(Token = "0x60027F5")]
	[Address(RVA = "0xA210E4", Offset = "0xA210E4", VA = "0xA210E4")]
	private void HandleRemoteNotifications()
	{
	}

	[Token(Token = "0x60027F6")]
	[Address(RVA = "0xA210E8", Offset = "0xA210E8", VA = "0xA210E8")]
	private void OnApplicationPause(bool isPaused)
	{
	}
}
