using Il2CppDummyDll;
using MirrorsAccount;

[Token(Token = "0x20001C0")]
public class SetClientDataRequest : BaseRequest<SetClientDataRequest>
{
	[Token(Token = "0x60009FC")]
	[Address(RVA = "0x97E70C", Offset = "0x97E70C", VA = "0x97E70C")]
	public SetClientDataRequest()
	{
	}

	[Token(Token = "0x60009FD")]
	[Address(RVA = "0x97E75C", Offset = "0x97E75C", VA = "0x97E75C")]
	public void SetupRequest(ClientData clientData)
	{
	}
}
