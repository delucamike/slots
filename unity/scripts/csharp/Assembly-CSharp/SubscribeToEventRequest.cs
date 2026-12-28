using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006B8")]
public class SubscribeToEventRequest : BaseRequest<SubscribeToEventRequest>
{
	[Token(Token = "0x6002679")]
	[Address(RVA = "0xA3F404", Offset = "0xA3F404", VA = "0xA3F404")]
	public SubscribeToEventRequest()
	{
	}

	[Token(Token = "0x600267A")]
	[Address(RVA = "0xA3F454", Offset = "0xA3F454", VA = "0xA3F454")]
	public void SetupRequest(Subscriber subscriber, string eventName, bool ignore = false)
	{
	}

	[Token(Token = "0x600267B")]
	[Address(RVA = "0xA3F5E4", Offset = "0xA3F5E4", VA = "0xA3F5E4", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x600267C")]
	[Address(RVA = "0xA3F5EC", Offset = "0xA3F5EC", VA = "0xA3F5EC", Slot = "24")]
	protected override RequestResult OnFailed()
	{
		return default;
	}
}
