using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x2000686")]
public class VersionConfigRequest : BaseRequest<VersionConfigRequest>
{
	[Token(Token = "0x40024FC")]
	[FieldOffset(Offset = "0xC0")]
	private VersionConfig _responseVersionConfig;

	[Token(Token = "0x1700035C")]
	public VersionConfig ResponseVersionConfig
	{
		[Token(Token = "0x6002578")]
		[Address(RVA = "0x9D0CE0", Offset = "0x9D0CE0", VA = "0x9D0CE0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002577")]
	[Address(RVA = "0x9D0C90", Offset = "0x9D0C90", VA = "0x9D0C90")]
	public VersionConfigRequest()
	{
	}

	[Token(Token = "0x6002579")]
	[Address(RVA = "0x9D0CE8", Offset = "0x9D0CE8", VA = "0x9D0CE8")]
	public void SetupRequest(MirrorsConst.GamePlatforms platformId)
	{
	}

	[Token(Token = "0x600257A")]
	[Address(RVA = "0x9D0DDC", Offset = "0x9D0DDC", VA = "0x9D0DDC", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
