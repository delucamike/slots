using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006C7")]
public class FetchWalletRequest : BaseRequest<FetchWalletRequest>
{
	[Token(Token = "0x4002547")]
	[FieldOffset(Offset = "0xC0")]
	private WalletList _requestedWallet;

	[Token(Token = "0x170003A1")]
	public WalletList RequestedWallet
	{
		[Token(Token = "0x60026A3")]
		[Address(RVA = "0xA11BEC", Offset = "0xA11BEC", VA = "0xA11BEC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60026A2")]
	[Address(RVA = "0xA11B9C", Offset = "0xA11B9C", VA = "0xA11B9C")]
	public FetchWalletRequest()
	{
	}

	[Token(Token = "0x60026A4")]
	[Address(RVA = "0xA11BF4", Offset = "0xA11BF4", VA = "0xA11BF4")]
	public void SetupRequest(string currency)
	{
	}

	[Token(Token = "0x60026A5")]
	[Address(RVA = "0xA11D58", Offset = "0xA11D58", VA = "0xA11D58", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
