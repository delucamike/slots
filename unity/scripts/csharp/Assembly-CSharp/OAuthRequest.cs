using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using MirrorsAccount;

[Token(Token = "0x200061D")]
public class OAuthRequest : BaseRequest<OAuthRequest>
{
	[Token(Token = "0x200061E")]
	private class OAuthBody
	{
		[Token(Token = "0x40023A3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public ClientData ClientData;

		[Token(Token = "0x6002337")]
		[Address(RVA = "0x185ADF0", Offset = "0x185ADF0", VA = "0x185ADF0")]
		public OAuthBody()
		{
		}
	}

	[Token(Token = "0x40023A1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
	private string _providerName;

	[Token(Token = "0x40023A2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
	private OAuthStepToken _responseToken;

	[Token(Token = "0x17000309")]
	public OAuthStepToken ResponseToken
	{
		[Token(Token = "0x600232F")]
		[Address(RVA = "0x185AC8C", Offset = "0x185AC8C", VA = "0x185AC8C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600232E")]
	[Address(RVA = "0x185AC0C", Offset = "0x185AC0C", VA = "0x185AC0C")]
	public OAuthRequest()
	{
	}

	[Token(Token = "0x6002330")]
	[Address(RVA = "0x185AC94", Offset = "0x185AC94", VA = "0x185AC94")]
	public void SetupRequest(string providerName, OAuthParam oAuthParam, [Optional] ClientData clientData)
	{
	}

	[Token(Token = "0x6002331")]
	[Address(RVA = "0x185ADF8", Offset = "0x185ADF8", VA = "0x185ADF8")]
	public void SetupRequest(string providerName, string playerId, string bundleId, ulong timeStamp, string salt, string publicKeyUrl, string signature, string playerName, List<string> friendsId, string playerImage, [Optional] ClientData clientData)
	{
	}

	[Token(Token = "0x6002332")]
	[Address(RVA = "0x185B0F0", Offset = "0x185B0F0", VA = "0x185B0F0", Slot = "26")]
	public override bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x6002333")]
	[Address(RVA = "0x185B0F8", Offset = "0x185B0F8", VA = "0x185B0F8", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x6002334")]
	[Address(RVA = "0x185B280", Offset = "0x185B280", VA = "0x185B280")]
	private RequestResult OnSocialSucceeded()
	{
		return default;
	}

	[Token(Token = "0x6002335")]
	[Address(RVA = "0x185B488", Offset = "0x185B488", VA = "0x185B488")]
	private RequestResult OnTwitterSucceeded()
	{
		return default;
	}

	[Token(Token = "0x6002336")]
	[Address(RVA = "0x185B54C", Offset = "0x185B54C", VA = "0x185B54C")]
	private RequestResult OnGameCenterSucceeded()
	{
		return default;
	}
}
