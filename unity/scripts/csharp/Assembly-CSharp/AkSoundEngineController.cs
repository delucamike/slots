using Il2CppDummyDll;

[Token(Token = "0x2000A19")]
public class AkSoundEngineController
{
	[Token(Token = "0x400331F")]
	[FieldOffset(Offset = "0x0")]
	public static readonly string s_DefaultBasePath;

	[Token(Token = "0x4003320")]
	[FieldOffset(Offset = "0x8")]
	public static string s_Language;

	[Token(Token = "0x4003321")]
	[FieldOffset(Offset = "0x10")]
	public static int s_DefaultPoolSize;

	[Token(Token = "0x4003322")]
	[FieldOffset(Offset = "0x14")]
	public static int s_LowerPoolSize;

	[Token(Token = "0x4003323")]
	[FieldOffset(Offset = "0x18")]
	public static int s_StreamingPoolSize;

	[Token(Token = "0x4003324")]
	[FieldOffset(Offset = "0x1C")]
	public static int s_PreparePoolSize;

	[Token(Token = "0x4003325")]
	[FieldOffset(Offset = "0x20")]
	public static float s_MemoryCutoffThreshold;

	[Token(Token = "0x4003326")]
	[FieldOffset(Offset = "0x24")]
	public static int s_MonitorPoolSize;

	[Token(Token = "0x4003327")]
	[FieldOffset(Offset = "0x28")]
	public static int s_MonitorQueuePoolSize;

	[Token(Token = "0x4003328")]
	[FieldOffset(Offset = "0x2C")]
	public static int s_CallbackManagerBufferSize;

	[Token(Token = "0x4003329")]
	[FieldOffset(Offset = "0x30")]
	public static bool s_EngineLogging;

	[Token(Token = "0x400332A")]
	[FieldOffset(Offset = "0x34")]
	public static int s_SpatialAudioPoolSize;

	[Token(Token = "0x400332B")]
	[FieldOffset(Offset = "0x10")]
	public string basePath;

	[Token(Token = "0x400332C")]
	[FieldOffset(Offset = "0x18")]
	public string language;

	[Token(Token = "0x400332D")]
	[FieldOffset(Offset = "0x20")]
	public bool engineLogging;

	[Token(Token = "0x400332E")]
	[FieldOffset(Offset = "0x38")]
	private static AkSoundEngineController ms_Instance;

	[Token(Token = "0x170008CB")]
	public static AkSoundEngineController Instance
	{
		[Token(Token = "0x60047E4")]
		[Address(RVA = "0xB670B0", Offset = "0xB670B0", VA = "0xB670B0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60047E3")]
	[Address(RVA = "0xB67018", Offset = "0xB67018", VA = "0xB67018")]
	private AkSoundEngineController()
	{
	}

	[Token(Token = "0x60047E5")]
	[Address(RVA = "0xB67170", Offset = "0xB67170", VA = "0xB67170", Slot = "1")]
	~AkSoundEngineController()
	{
	}

	[Token(Token = "0x60047E6")]
	[Address(RVA = "0xB6725C", Offset = "0xB6725C", VA = "0xB6725C")]
	public static string GetDecodedBankFolder()
	{
		return null;
	}

	[Token(Token = "0x60047E7")]
	[Address(RVA = "0xB672A4", Offset = "0xB672A4", VA = "0xB672A4")]
	public static string GetDecodedBankFullPath()
	{
		return null;
	}

	[Token(Token = "0x60047E8")]
	[Address(RVA = "0xB67374", Offset = "0xB67374", VA = "0xB67374")]
	public void LateUpdate()
	{
	}

	[Token(Token = "0x60047E9")]
	[Address(RVA = "0xB67428", Offset = "0xB67428", VA = "0xB67428")]
	public void Init(AkInitializer akInitializer)
	{
	}

	[Token(Token = "0x60047EA")]
	[Address(RVA = "0xB67BF4", Offset = "0xB67BF4", VA = "0xB67BF4")]
	public void OnDisable()
	{
	}

	[Token(Token = "0x60047EB")]
	[Address(RVA = "0xB67BF8", Offset = "0xB67BF8", VA = "0xB67BF8")]
	public void Terminate()
	{
	}

	[Token(Token = "0x60047EC")]
	[Address(RVA = "0xB67FB0", Offset = "0xB67FB0", VA = "0xB67FB0")]
	public void OnApplicationPause(bool pauseStatus)
	{
	}

	[Token(Token = "0x60047ED")]
	[Address(RVA = "0xB6808C", Offset = "0xB6808C", VA = "0xB6808C")]
	public void OnApplicationFocus(bool focus)
	{
	}

	[Token(Token = "0x60047EE")]
	[Address(RVA = "0xB67FBC", Offset = "0xB67FBC", VA = "0xB67FBC")]
	private void ActivateAudio(bool activate)
	{
	}
}
