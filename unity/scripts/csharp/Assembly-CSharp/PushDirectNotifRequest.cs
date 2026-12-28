using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006B5")]
public class PushDirectNotifRequest : BaseRequest<PushDirectNotifRequest>
{
	[Token(Token = "0x600266D")]
	[Address(RVA = "0x994E48", Offset = "0x994E48", VA = "0x994E48")]
	public PushDirectNotifRequest()
	{
	}

	[Token(Token = "0x600266E")]
	[Address(RVA = "0x994E98", Offset = "0x994E98", VA = "0x994E98")]
	public void SetupRequest(PushDirectNotification notif)
	{
	}

	[Token(Token = "0x600266F")]
	[Address(RVA = "0x994FD8", Offset = "0x994FD8", VA = "0x994FD8", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x6002670")]
	[Address(RVA = "0x995094", Offset = "0x995094", VA = "0x995094", Slot = "24")]
	protected override RequestResult OnFailed()
	{
		return default;
	}
}
