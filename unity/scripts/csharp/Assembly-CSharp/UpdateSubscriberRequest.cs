using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006B9")]
public class UpdateSubscriberRequest : BaseRequest<UpdateSubscriberRequest>
{
	[Token(Token = "0x600267D")]
	[Address(RVA = "0x8EC400", Offset = "0x8EC400", VA = "0x8EC400")]
	public UpdateSubscriberRequest()
	{
	}

	[Token(Token = "0x600267E")]
	[Address(RVA = "0x8EC450", Offset = "0x8EC450", VA = "0x8EC450")]
	public void SetupRequest(Subscriber subscriber)
	{
	}

	[Token(Token = "0x600267F")]
	[Address(RVA = "0x8EC578", Offset = "0x8EC578", VA = "0x8EC578", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
