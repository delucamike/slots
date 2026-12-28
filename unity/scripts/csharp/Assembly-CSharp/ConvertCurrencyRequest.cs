using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006C6")]
public class ConvertCurrencyRequest : BaseRequest<ConvertCurrencyRequest>
{
	[Token(Token = "0x4002546")]
	[FieldOffset(Offset = "0xC0")]
	private WalletConvert _walletConvertResponse;

	[Token(Token = "0x170003A0")]
	public WalletConvert WalletConvertResponse
	{
		[Token(Token = "0x600269F")]
		[Address(RVA = "0x94E100", Offset = "0x94E100", VA = "0x94E100")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600269E")]
	[Address(RVA = "0x94E0B0", Offset = "0x94E0B0", VA = "0x94E0B0")]
	public ConvertCurrencyRequest()
	{
	}

	[Token(Token = "0x60026A0")]
	[Address(RVA = "0x94E108", Offset = "0x94E108", VA = "0x94E108")]
	public void SetupRequest(string sourceCurrency, string targetCurrency, uint amount)
	{
	}

	[Token(Token = "0x60026A1")]
	[Address(RVA = "0x94E2E4", Offset = "0x94E2E4", VA = "0x94E2E4", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
