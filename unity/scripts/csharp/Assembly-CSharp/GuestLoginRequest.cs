using System.Runtime.InteropServices;
using Il2CppDummyDll;
using MirrorsAccount;

[Token(Token = "0x200061A")]
public class GuestLoginRequest : BaseRequest<GuestLoginRequest>
{
	[Token(Token = "0x200061B")]
	private class GuestLoginBody
	{
		[Token(Token = "0x40023A0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public ClientData ClientData;

		[Token(Token = "0x6002329")]
		[Address(RVA = "0x9AE86C", Offset = "0x9AE86C", VA = "0x9AE86C")]
		public GuestLoginBody()
		{
		}
	}

	[Token(Token = "0x6002325")]
	[Address(RVA = "0x9AE610", Offset = "0x9AE610", VA = "0x9AE610")]
	public GuestLoginRequest()
	{
	}

	[Token(Token = "0x6002326")]
	[Address(RVA = "0x9AE660", Offset = "0x9AE660", VA = "0x9AE660")]
	public void SetupRequest([Optional] ClientData clientData)
	{
	}

	[Token(Token = "0x6002327")]
	[Address(RVA = "0x9AE874", Offset = "0x9AE874", VA = "0x9AE874", Slot = "26")]
	public override bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x6002328")]
	[Address(RVA = "0x9AE87C", Offset = "0x9AE87C", VA = "0x9AE87C", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
