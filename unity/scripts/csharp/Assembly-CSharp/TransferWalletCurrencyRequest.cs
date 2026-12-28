using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006C8")]
public class TransferWalletCurrencyRequest : BaseRequest<TransferWalletCurrencyRequest>
{
	[Token(Token = "0x4002548")]
	[FieldOffset(Offset = "0xC0")]
	private WalletBalance _transferWalletResponse;

	[Token(Token = "0x170003A2")]
	public WalletBalance TransferWalletResponse
	{
		[Token(Token = "0x60026A7")]
		[Address(RVA = "0x8D3750", Offset = "0x8D3750", VA = "0x8D3750")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60026A6")]
	[Address(RVA = "0x8D3700", Offset = "0x8D3700", VA = "0x8D3700")]
	public TransferWalletCurrencyRequest()
	{
	}

	[Token(Token = "0x60026A8")]
	[Address(RVA = "0x8D3758", Offset = "0x8D3758", VA = "0x8D3758")]
	public void SetupRequest(string currency, uint amount, string userId)
	{
	}

	[Token(Token = "0x60026A9")]
	[Address(RVA = "0x8D3924", Offset = "0x8D3924", VA = "0x8D3924", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
