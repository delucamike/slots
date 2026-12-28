using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x2000123")]
public class DefaultSetupManager : ManagerSingleton<DefaultSetupManager>
{
	[Token(Token = "0x400052D")]
	[FieldOffset(Offset = "0x18")]
	public GameConfig DefaultGameConfigData;

	[Token(Token = "0x400052E")]
	[FieldOffset(Offset = "0x20")]
	public AuthService DefaultAuthService;

	[Token(Token = "0x400052F")]
	[FieldOffset(Offset = "0x28")]
	public SpinService DefaultSpinService;

	[Token(Token = "0x4000530")]
	[FieldOffset(Offset = "0x30")]
	public NewFeaturesConfiguration DefaultNewFeaturesConfiguration;

	[Token(Token = "0x4000531")]
	[FieldOffset(Offset = "0x38")]
	public GDPRData DefaultGDPRData;

	[Token(Token = "0x60005C5")]
	[Address(RVA = "0x95C5B0", Offset = "0x95C5B0", VA = "0x95C5B0")]
	public DefaultSetupManager()
	{
	}

	[Token(Token = "0x60005C6")]
	[Address(RVA = "0x95C620", Offset = "0x95C620", VA = "0x95C620", Slot = "5")]
	protected override void Awake()
	{
	}
}
