using Il2CppDummyDll;

namespace Bhvr.ResourceManager.Mirrors;

[Token(Token = "0x200074E")]
public class ConfigRequest : BaseRequest<ConfigRequest>
{
	[Token(Token = "0x4002696")]
	[FieldOffset(Offset = "0xC0")]
	private Config _responseConfig;

	[Token(Token = "0x4002697")]
	[FieldOffset(Offset = "0xC8")]
	private string _key;

	[Token(Token = "0x170003EA")]
	public Config ResponseConfig
	{
		[Token(Token = "0x600292C")]
		[Address(RVA = "0x1929F54", Offset = "0x1929F54", VA = "0x1929F54")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600292B")]
	[Address(RVA = "0x1929F04", Offset = "0x1929F04", VA = "0x1929F04")]
	public ConfigRequest()
	{
	}

	[Token(Token = "0x600292D")]
	[Address(RVA = "0x1929F5C", Offset = "0x1929F5C", VA = "0x1929F5C")]
	public void SetupRequest(string key)
	{
	}

	[Token(Token = "0x600292E")]
	[Address(RVA = "0x192A044", Offset = "0x192A044", VA = "0x192A044", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
