using Il2CppDummyDll;

[Token(Token = "0x20006BC")]
public abstract class BasePurchaseValidationRequest<T> : BaseRequest<T> where T : class, IRequest
{
	[Token(Token = "0x4002541")]
	private const string kValid = "valid";

	[Token(Token = "0x4002542")]
	[FieldOffset(Offset = "0x0")]
	protected bool _isPurchaseValid;

	[Token(Token = "0x4002543")]
	[FieldOffset(Offset = "0x0")]
	protected RequestErrorCode _errorCode;

	[Token(Token = "0x1700039D")]
	public bool IsPurchaseValid
	{
		[Token(Token = "0x6002685")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700039E")]
	public RequestErrorCode ErrorCode
	{
		[Token(Token = "0x6002686")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6002684")]
	protected BasePurchaseValidationRequest()
	{
	}

	[Token(Token = "0x6002687")]
	public override bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x6002688")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x6002689")]
	protected override RequestResult OnFailed()
	{
		return default;
	}
}
