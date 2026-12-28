using System;
using Il2CppDummyDll;

[Token(Token = "0x20006BD")]
public abstract class BaseSubscriptionValidationRequest<T> : BasePurchaseValidationRequest<T> where T : class, IRequest
{
	[Token(Token = "0x4002544")]
	private const string kExpiration = "expiration";

	[Token(Token = "0x4002545")]
	[FieldOffset(Offset = "0x0")]
	private DateTime _expirationDate;

	[Token(Token = "0x1700039F")]
	public DateTime ExpirationDate
	{
		[Token(Token = "0x600268B")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600268A")]
	protected BaseSubscriptionValidationRequest()
	{
	}

	[Token(Token = "0x600268C")]
	public override bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x600268D")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
