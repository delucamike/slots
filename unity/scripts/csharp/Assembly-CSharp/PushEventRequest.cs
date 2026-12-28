using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006B6")]
public class PushEventRequest : BaseRequest<PushEventRequest>
{
	[Token(Token = "0x6002671")]
	[Address(RVA = "0x995300", Offset = "0x995300", VA = "0x995300")]
	public PushEventRequest()
	{
	}

	[Token(Token = "0x6002672")]
	[Address(RVA = "0x995350", Offset = "0x995350", VA = "0x995350")]
	public void SetupRequest(string eventName, PushdPayload payload)
	{
	}

	[Token(Token = "0x6002673")]
	[Address(RVA = "0x995470", Offset = "0x995470", VA = "0x995470", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x6002674")]
	[Address(RVA = "0x995478", Offset = "0x995478", VA = "0x995478", Slot = "24")]
	protected override RequestResult OnFailed()
	{
		return default;
	}
}
