using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006B7")]
public class RegisterSubscriberRequest : BaseRequest<RegisterSubscriberRequest>
{
	[Token(Token = "0x4002540")]
	[FieldOffset(Offset = "0xC0")]
	private Subscriber _responseSubscriber;

	[Token(Token = "0x1700039C")]
	public Subscriber ResponseSubscriber
	{
		[Token(Token = "0x6002676")]
		[Address(RVA = "0xA20478", Offset = "0xA20478", VA = "0xA20478")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002675")]
	[Address(RVA = "0xA20428", Offset = "0xA20428", VA = "0xA20428")]
	public RegisterSubscriberRequest()
	{
	}

	[Token(Token = "0x6002677")]
	[Address(RVA = "0xA20480", Offset = "0xA20480", VA = "0xA20480")]
	public void SetupRequest(Subscriber subscriber)
	{
	}

	[Token(Token = "0x6002678")]
	[Address(RVA = "0xA205B4", Offset = "0xA205B4", VA = "0xA205B4", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
