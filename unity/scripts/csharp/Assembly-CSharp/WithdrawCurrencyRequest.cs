using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006C9")]
public class WithdrawCurrencyRequest : BaseRequest<WithdrawCurrencyRequest>
{
	[Token(Token = "0x4002549")]
	[FieldOffset(Offset = "0xC0")]
	private WalletBalance _withdrawWalletResponse;

	[Token(Token = "0x170003A3")]
	public WalletBalance WithdrawWalletResponse
	{
		[Token(Token = "0x60026AB")]
		[Address(RVA = "0x9F0848", Offset = "0x9F0848", VA = "0x9F0848")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60026AA")]
	[Address(RVA = "0x9F07F8", Offset = "0x9F07F8", VA = "0x9F07F8")]
	public WithdrawCurrencyRequest()
	{
	}

	[Token(Token = "0x60026AC")]
	[Address(RVA = "0x9F0850", Offset = "0x9F0850", VA = "0x9F0850")]
	public void SetupRequest(string currency, uint amount, string reason)
	{
	}

	[Token(Token = "0x60026AD")]
	[Address(RVA = "0x9F0A1C", Offset = "0x9F0A1C", VA = "0x9F0A1C", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
